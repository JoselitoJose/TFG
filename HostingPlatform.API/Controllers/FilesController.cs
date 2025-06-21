// HostingPlatform.API/Controllers/FilesController.cs
// Este controlador me servira para exponer los endpoints de S3 y gestionar el registro en la base de datos

using HostingPlatform.API.Data;
using HostingPlatform.API.Models;
using HostingPlatform.API.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System;
using System.IO;
using System.Linq;
using Amazon.S3.Model;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using System.Net.Sockets;



public class CreateFolderRequest
{
    public int UserId { get; set; }
    public int? HostingId { get; set; }
    public string ParentKey { get; set; } = "";    // puede quedar vacío
    public string FolderName { get; set; } = null!;
}

public class MoveFileRequest
{
    public string NewKey { get; set; } = null!;
}




namespace HostingPlatform.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class FilesController : ControllerBase
    {
        private readonly AwsService _awsService;
        private readonly AppDbContext _context;
        private const string BucketName = "mi-proyecto-hosting-bucket";
        private readonly ILogger<FilesController> _logger;

        public FilesController(AwsService aws, AppDbContext db)
        {
            _awsService = aws;
            _context = db;
        }

        /*
            Obtener al usuario (vía UserId) para extraer su S3Prefix
            Tomar el nombre original del archivo de request.File.FileName
            Construir la clave en S3 con User.S3Prefix y el nombre original del archivo
            Subir el archivo y guardar la referencia en la base de datos
        */

        // ------------------------------------------------------------
        // 1) Subida de archivo y regiistro en la BD
        // ------------------------------------------------------------
        [HttpPost("upload")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Upload([FromForm] FileUploadDto dto)
        {
            if (dto.File.Length == 0) return BadRequest("Empty file");

            var username = User.FindFirst("cognito:username")?.Value
                       ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                       ?? User.Identity?.Name;
            if (string.IsNullOrWhiteSpace(username)) return Unauthorized();

            var user = await _context.Users.SingleAsync(u => u.UserName == username);

            var prefix = string.IsNullOrWhiteSpace(dto.Prefix)
                           ? user.S3Prefix.TrimEnd('/')
                           : dto.Prefix.TrimEnd('/');

            var key = $"{prefix}/{dto.File.FileName}";
            await _awsService.UploadFileToS3Async(BucketName, key, dto.File.OpenReadStream());

            var record = new UserFile
            {
                UserId = user.Id,
                HostingId = dto.HostingId,
                FileName = dto.File.FileName,
                FileKey = key,
                S3Url = $"https://{BucketName}.s3.amazonaws.com/{Uri.EscapeDataString(key)}",
                UploadDate = DateTime.UtcNow
            };
            _context.UserFiles.Add(record);
            await _context.SaveChangesAsync();
            return Ok(record);
        }





        // Endpoint para listar archivos de un usuario (opcionalmente filtrados por hosting)
        [HttpGet("list")]
        public async Task<IActionResult> List([FromQuery] string? prefix, [FromQuery] int? hostingId)
        {
            // 1) intenta varios claims; si no hay → 401
            var username =
                User.FindFirst("cognito:username")?.Value ??
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value ??
                User.Identity?.Name;

            if (string.IsNullOrWhiteSpace(username))
                return Unauthorized("Usuario no autenticado (sin claim de username).");

            // 2) busca en tu BD
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserName == username);
            if (user == null)
                return Unauthorized("Usuario no registrado.");

            // 3) resto de la lógica…
            var basePrefix = user.S3Prefix.TrimEnd('/') + "/";

            IQueryable<UserFile> q = _context.UserFiles.Where(f => f.UserId == user.Id);
            if (hostingId.HasValue) q = q.Where(f => f.HostingId == hostingId);

            if (!string.IsNullOrWhiteSpace(prefix))
            {
                if (!prefix.StartsWith(basePrefix)) return Forbid();
                q = q.Where(f => f.FileKey.StartsWith(prefix));
            }

            return Ok(await q.ToListAsync());
        }





        /*public async Task<IActionResult> ListFiles([FromQuery] int userId, [FromQuery] int? hostingId)
        {
            // Consulta los archivos en la BD asociados al usuario (y, si se especifica, al hosting)
            var filesQuery = _context.UserFiles.AsQueryable().Where(f => f.UserId == userId);
            if (hostingId.HasValue)
            {
                filesQuery = filesQuery.Where(f => f.HostingId == hostingId.Value);
            }
            var files = await filesQuery.ToListAsync();
            return Ok(files);
        }*/





        [HttpPost("folder")]
        public async Task<IActionResult> CreateFolder([FromBody] CreateFolderRequest dto)
        {
            // 1) Extrae el username real
            var username = User.FindFirst("cognito:username")?.Value
                        ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                        ?? User.Identity?.Name;
            if (string.IsNullOrWhiteSpace(username))
                return Unauthorized("Sin claim de username.");

            // 2) Busca al usuario
            var user = await _context.Users
                                     .AsNoTracking()
                                     .FirstOrDefaultAsync(u => u.UserName == username);
            if (user == null)
                return Unauthorized("Usuario no registrado.");

            // 3) Prefijos
            var basePrefix = $"{user.S3Prefix.TrimEnd('/')}/";
            var parent = string.IsNullOrWhiteSpace(dto.ParentKey)
                               ? basePrefix
                               : dto.ParentKey.TrimEnd('/') + "/";
            if (!parent.StartsWith(basePrefix))
                return Forbid();

            // 4) Construye la clave y el nombre seguro
            var safeName = dto.FolderName.Trim().Replace(" ", "_");
            var folderKey = $"{parent}{safeName}/";

            // 5) Crea la “carpeta” en S3
            await _awsService.CreateEmptyFolder(folderKey.TrimEnd('/'));

            // 6) Registra en BD INCLUYENDO S3Url = "" para no violar NOT NULL
            var uf = new UserFile
            {
                UserId = user.Id,
                HostingId = dto.HostingId,
                FileName = safeName,
                FileKey = folderKey,
                S3Url = "",                    // ← aquí
                UploadDate = DateTime.UtcNow
            };
            _context.UserFiles.Add(uf);
            await _context.SaveChangesAsync();

            // 7) Devuelve el registro creado
            return Ok(uf);
        }





        // Mueve o renombra un archivo o carpeta dentro del S3 del usuario
        // me aseguro de que ni origen ni destino salgan de su prefijo

        // ------------------------------------------------------------
        // 2) Mover/Renombrar archivo o carpeta
        // ------------------------------------------------------------
        [HttpPut("move/{id}")]
        public async Task<IActionResult> MoveFile(int id, [FromBody] MoveFileRequest req)
        {
            // 1) Buscar entrada
            var uf = await _context.UserFiles.FindAsync(id);
            if (uf == null) return NotFound("Entrada no encontrada.");

            // 2) Validar que el usuario propio
            var user = await _context.Users.FindAsync(uf.UserId);
            if (user == null) return BadRequest("Usuario no existe.");

            var basePrefix = user.S3Prefix.TrimEnd('/') + "/";

            // 3) Comprobar prefijos
            if (!uf.FileKey.StartsWith(basePrefix)) return Forbid();
            if (!req.NewKey.Trim().StartsWith(basePrefix)) return Forbid();

            var oldKey = uf.FileKey;
            var newKey = req.NewKey.Trim();

            // 4) Si es carpeta, mover todo el contenido recursivamente
            if (oldKey.EndsWith("/"))
            {
                var objects = await _awsService.ListFilesInBucketAsync(BucketName, oldKey);
                foreach (var obj in objects)
                {
                    var relative = obj.Key.Substring(oldKey.Length);
                    var dest = newKey.TrimEnd('/') + "/" + relative;

                    // Copiar + borrar en S3
                    await _awsService.CopyObjectAsync(BucketName, obj.Key, dest);
                    await _awsService.DeleteFileFromS3Async(BucketName, obj.Key);

                    // Actualizar cada registro en BD (incluyendo S3Url)
                    var entry = await _context.UserFiles.FirstOrDefaultAsync(f => f.FileKey == obj.Key);
                    if (entry != null)
                    {
                        entry.FileKey = dest;
                        entry.FileName = Path.GetFileName(dest);
                        entry.S3Url = $"https://{BucketName}.s3.amazonaws.com/{Uri.EscapeDataString(dest)}";
                    }
                }
                await _context.SaveChangesAsync();
                return Ok();
            }
            else
            {
                // 5) Archivo único: copiar, borrar y actualizar registro
                await _awsService.CopyObjectAsync(BucketName, oldKey, newKey);
                await _awsService.DeleteFileFromS3Async(BucketName, oldKey);

                uf.FileKey = newKey;
                uf.FileName = Path.GetFileName(newKey);
                uf.S3Url = $"https://{BucketName}.s3.amazonaws.com/{Uri.EscapeDataString(newKey)}";

                await _context.SaveChangesAsync();
                return Ok(uf);
            }
        }






        // Endpoint para eliminar un archivo: se elimina el registro en la BD y el archivo en S3
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFile(int id)     //, [FromQuery] string bucket)
           
        {
            // Para que el usuario no tenga que especificar el bucket
            string bucketName = "mi-proyecto-hosting-bucket";

            var userFile = await _context.UserFiles.FirstOrDefaultAsync(f => f.Id == id);
            if (userFile == null)
            {
                return NotFound("Archivo no encontrado.");
            }

            try
            {
                // Eliminar el archivo de S3
                var deleted = await _awsService.DeleteFileFromS3Async(bucketName, userFile.FileKey);
                if (!deleted)
                {
                    return StatusCode(500, "No se pudo eliminar el archivo de S3.");
                }

                // Eliminar el registro de la BD
                _context.UserFiles.Remove(userFile);
                await _context.SaveChangesAsync();

                return Ok(new { Message = "Archivo eliminado correctamente." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = ex.Message });
            }
        }
    }
}

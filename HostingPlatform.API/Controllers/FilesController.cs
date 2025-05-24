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
    public class FilesController : ControllerBase
    {
        private readonly AwsService _awsService;
        private readonly AppDbContext _context;
        private const string BucketName = "mi-proyecto-hosting-bucket";

        public FilesController(AwsService awsService, AppDbContext context)
        {
            _awsService = awsService;
            _context = context;
        }


        /*
            Obtener al usuario (vía UserId) para extraer su S3Prefix
            Tomar el nombre original del archivo de request.File.FileName
            Construir la clave en S3 con User.S3Prefix y el nombre original del archivo
            Subir el archivo y guardar la referencia en la base de datos
        */

        // Endpoint para subir un archivo a S3 y registrar el archivo en la BD
        [HttpPost("upload")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadFile([FromForm] FileUploadRequest request)
        {
            var user = await _context.Users.FindAsync(request.UserId);
            if (user == null) return BadRequest("Usuario no encontrado");

            if (request.File == null || request.File.Length == 0)
            {
                return BadRequest("No se proporcionó un archivo.");
            }


            // Decide el prefijo donde subir:
            // Si viene request.Prefix, úsalo; si no, usa solo el S3Prefix raíz
            var uploadPrefix = !string.IsNullOrEmpty(request.Prefix)
                ? request.Prefix.TrimEnd('/')   // quita slash final si lo hay
                : user.S3Prefix;

            // Construye la key completa:
            string bucket = "mi-proyecto-hosting-bucket"; // o muévelo a config
            string key = $"{uploadPrefix}/{request.File.FileName}";

            try
            {
                // Sube con el método genérico:
                await _awsService.UploadFileToS3Async(bucket, key, request.File.OpenReadStream());

                // Guarda en BD:
                var userFile = new UserFile
                {
                    UserId = user.Id,
                    HostingId = request.HostingId,
                    FileName = request.File.FileName,
                    FileKey = key,
                    S3Url = "",               // o genera URL firmada
                    UploadDate = DateTime.UtcNow
                };
                _context.UserFiles.Add(userFile);
                await _context.SaveChangesAsync();

                return Ok(new { Message = "Archivo subido exitosamente", File = userFile });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = ex.Message });
            }
        }



        // Endpoint para listar archivos de un usuario (opcionalmente filtrados por hosting)
        [HttpGet("list")]
        public async Task<IActionResult> ListFiles(
            [FromQuery] int userId,
            [FromQuery] int? hostingId,
            [FromQuery] string? prefix  // <-- nuevo parámetro
         ){
            // 1) validar userId
            var user = await _context.Users.FindAsync(userId);
            if (user == null) return BadRequest("Usuario no encontrado.");

            // 2) restringir al propio prefix del usuario
            var basePrefix = user.S3Prefix.TrimEnd('/') + "/";
            IQueryable < UserFile > filesQuery = _context.UserFiles
                    .Where(f => f.UserId == userId);
            if (hostingId.HasValue)
                filesQuery = filesQuery.Where(f => f.HostingId == hostingId.Value);
            
            if (!string.IsNullOrWhiteSpace(prefix))
            {
                // sólo permitir navegar dentro de la propia carpeta
                if (!prefix.StartsWith(basePrefix))
                    return Forbid();
                filesQuery = filesQuery.Where(f => f.FileKey.StartsWith(prefix));
            }

            var files = await filesQuery.ToListAsync();
            return Ok(files);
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





        // POST api/Files/folder
        [HttpPost("folder")]
        public async Task<IActionResult> CreateFolder([FromBody] CreateFolderRequest req)
        {
            // 1) Validar existencia de usuario
            var user = await _context.Users.FindAsync(req.UserId);
            if (user == null) return BadRequest("Usuario no encontrado.");

            // 2) Construir basePrefix y parent completo
            var basePrefix = user.S3Prefix.TrimEnd('/') + "/";
            var parent = string.IsNullOrWhiteSpace(req.ParentKey)
                             ? basePrefix
                             : req.ParentKey.TrimEnd('/') + "/";

            // 3) Evitar navegación fuera de su carpeta
            if (!parent.StartsWith(basePrefix))
                return Forbid();

            // 4) Construir la clave de la nueva carpeta
            var safeName = req.FolderName.Trim().Replace(" ", "_");
            var folderKey = $"{parent}{safeName}/";

            // 5) Crear carpeta vacía en S3
            await _awsService.CreateEmptyFolder(folderKey.TrimEnd('/'));

            // 6) Registrar en la BD
            var uf = new UserFile
            {
                UserId = req.UserId,
                HostingId = req.HostingId,
                FileName = safeName,
                FileKey = folderKey,
                S3Url = "",
                UploadDate = DateTime.UtcNow
            };
            _context.UserFiles.Add(uf);
            await _context.SaveChangesAsync();

            return Ok(uf);
        }




        // Mueve o renombra un archivo o carpeta dentro del S3 del usuario
        // me aseguro de que ni origen ni destino salgan de su prefijo

        // PUT api/Files/move/{id}
        [HttpPut("move/{id}")]
        public async Task<IActionResult> MoveFile(int id, [FromBody] MoveFileRequest req)
        {
            // 1) Buscar registro en BD
            var uf = await _context.UserFiles.FindAsync(id);
            if (uf == null) return NotFound("Entrada no encontrada.");

            // 2) Validar usuario
            var user = await _context.Users.FindAsync(uf.UserId);
            if (user == null) return BadRequest("Usuario no existe.");

            // 3) Base prefix
            var basePrefix = user.S3Prefix.TrimEnd('/') + "/";

            // 4) Asegurar que el key original pertenece al usuario
            var oldKey = uf.FileKey;
            if (!oldKey.StartsWith(basePrefix))
                return Forbid();

            // 5) Nueva clave solicitada
            var newKey = req.NewKey.Trim();
            if (!newKey.StartsWith(basePrefix))
                return Forbid();

            // 6) Si es carpeta (termina en '/'), mover todo el contenido
            if (oldKey.EndsWith("/"))
            {
                var objects = await _awsService.ListFilesInBucketAsync(BucketName, oldKey);
                foreach (var obj in objects)
                {
                    var relative = obj.Key.Substring(oldKey.Length);
                    var dest = newKey.TrimEnd('/') + "/" + relative;

                    // Copy + Delete
                    await _awsService.CopyObjectAsync(BucketName, obj.Key, dest);
                    await _awsService.DeleteFileFromS3Async(BucketName, obj.Key);

                    // Actualizar cada entrada en BD
                    var entry = await _context.UserFiles
                        .FirstOrDefaultAsync(f => f.FileKey == obj.Key);
                    if (entry != null)
                    {
                        entry.FileKey = dest;
                        entry.FileName = Path.GetFileName(dest);
                    }
                }
                await _context.SaveChangesAsync();
                return Ok();
            }
            else
            {
                // 7) Un único archivo
                await _awsService.CopyObjectAsync(BucketName, oldKey, newKey);
                await _awsService.DeleteFileFromS3Async(BucketName, oldKey);

                // 8) Actualizar BD
                uf.FileKey = newKey;
                uf.FileName = Path.GetFileName(newKey);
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

// HostingPlatform.API/Controllers/FilesController.cs
// Este controlador me servira para exponer los endpoints de S3 y gestionar el registro en la base de datos

using HostingPlatform.API.Data;
using HostingPlatform.API.Models;
using HostingPlatform.API.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;

namespace HostingPlatform.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FilesController : ControllerBase
    {
        private readonly AwsService _awsService;
        private readonly AppDbContext _context;

        public FilesController(AwsService awsService, AppDbContext context)
        {
            _awsService = awsService;
            _context = context;
        }



        
        // Endpoint para subir un archivo a S3 y registrar el archivo en la BD
        [HttpPost("upload")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadFile([FromForm] FileUploadRequest request)
        {
            if (!ModelState.IsValid)
            {
                // Esto devuelve los errores de validación en el response body
                return BadRequest(ModelState);
            }

            if (request.File == null || request.File.Length == 0)
            {
                return BadRequest("No se proporcionó un archivo.");
            }

            // Para que el usuario no tenga que especificar el bucket
            string bucketName = "mi-proyecto-hosting-bucket";

            // Opcional: Generar un key único (se puede incluir el UserId y la fecha)
            var fileKey = $"{request.UserId}/{DateTime.UtcNow:yyyyMMddHHmmss}_{request.File.FileName}";

            try
            {
                // Subir archivo a S3
                var etag = await _awsService.UploadFileToS3Async(bucketName, fileKey, request.File.OpenReadStream());

                // Registrar el archivo en la base de datos
                var userFile = new UserFile
                {
                    UserId = request.UserId,
                    HostingId = request.HostingId,
                    FileName = request.File.FileName,
                    FileKey = fileKey,
                    S3Url = etag, // Puedes generar una URL firmada en el futuro si lo necesitas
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
        public async Task<IActionResult> ListFiles([FromQuery] int userId, [FromQuery] int? hostingId)
        {
            // Consulta los archivos en la BD asociados al usuario (y, si se especifica, al hosting)
            var filesQuery = _context.UserFiles.AsQueryable().Where(f => f.UserId == userId);
            if (hostingId.HasValue)
            {
                filesQuery = filesQuery.Where(f => f.HostingId == hostingId.Value);
            }
            var files = await filesQuery.ToListAsync();
            return Ok(files);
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

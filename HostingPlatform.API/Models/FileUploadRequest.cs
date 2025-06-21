// HostingPlatform.API/Models/FileUploadRequest.cs
//DTO que agrupe la información necesaria para la subida de archivos
// Models/FileUploadRequest.cs

// HostingPlatform.API/Models/FileUploadRequest.cs
// HostingPlatform.API/Models/FileUploadRequest.cs
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HostingPlatform.API.Models
{
    public class FileUploadRequest
    {
        [FromForm(Name = "File")]
        public IFormFile File { get; set; } = default!;

        [FromForm(Name = "Prefix")]
        public string? Prefix { get; set; }

        [FromForm(Name = "HostingId")]
        public int? HostingId { get; set; }
    }
}







/*using Microsoft.AspNetCore.Http;

namespace HostingPlatform.API.Models
{
    public class FileUploadRequest
    {
        // Nombre del bucket (si deseas que el cliente lo especifique; si no, puedes fijarlo en configuración)
        public string? Bucket { get; set; }  // Permite null

        // Nombre que tendrá el archivo en S3 (puedes generar uno si no se proporciona)
        public string? FileName { get; set; } // Permite null

        // Prefijo completo dentro del bucket (ej: "usuario123/carpeta1/")
        public string? Prefix { get; set; }

        // Archivo a subir (provisto desde el formulario)
        public IFormFile File { get; set; }

        // Identificador del usuario al que se asocia el archivo
        public int UserId { get; set; }

        // (Opcional) Identificador del servicio de hosting al que se asocia
        public int? HostingId { get; set; }
    }
}
*/
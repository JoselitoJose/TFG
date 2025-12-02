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




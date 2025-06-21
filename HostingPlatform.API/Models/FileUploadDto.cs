using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace HostingPlatform.API.Models
{
    // Models/FileUploadDto.cs  (nuevo)
    public sealed class FileUploadDto
    {
        [Required] public IFormFile File { get; set; } = default!;
        public string? Prefix { get; set; }
        public int? HostingId { get; set; }
    }

}

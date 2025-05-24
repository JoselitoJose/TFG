using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace HostingPlatform.API.Models
{
    public class FileUploadDto
    {
        public IFormFile File { get; set; }  // “file”
        public string? ParentKey { get; set; }  // “parentKey”
        public int? HostingId { get; set; }  // “hostingId”
    }
}

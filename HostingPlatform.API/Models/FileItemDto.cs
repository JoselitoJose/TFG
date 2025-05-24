// Models/FileItemDto.cs
namespace HostingPlatform.API.Models
{
    public class FileItemDto
    {
        public int? Id { get; set; }   // null si es carpeta no registrada
        public string Name { get; set; }   // nombre de archivo o carpeta
        public string Key { get; set; }   // ruta completa en S3: prefix/.../name[+/]
        public bool IsFolder { get; set; }
        public DateTime? UploadDate { get; set; }
    }
}

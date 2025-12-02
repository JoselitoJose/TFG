// Models/CreateFolderRequest.cs
namespace HostingPlatform.API.Models
{

    public class CreateFolderDto
    {
        public string FolderName { get; set; } = null!;
        public string? ParentKey { get; set; }
        public int? HostingId { get; set; }
    }

    public class MoveFileRequest
    {
        public string NewKey { get; set; }        // clave completa nueva en S3
    }
}

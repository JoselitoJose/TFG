// Models/CreateFolderRequest.cs
namespace HostingPlatform.API.Models
{
    public class CreateFolderRequest
    {
        public string FolderName { get; set; }
        public string? ParentKey { get; set; }   // ruta S3 de carpeta padre (termina en “/”)
        public int? HostingId { get; set; }   // (opcional)
    }

    public class MoveFileRequest
    {
        public string NewKey { get; set; }        // clave completa nueva en S3
    }
}

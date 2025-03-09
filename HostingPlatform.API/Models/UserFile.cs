// HostingPlatform.API/Models/UserFile.cs

// Modelo para Registrar Archivos

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HostingPlatform.API.Models
{
    public class UserFile
    {
        [Key]
        public int Id { get; set; }

        // ID del usuario al que pertenece el archivo (puedes usar string si tu sistema de usuarios lo requiere)
        public int UserId { get; set; }

        // Opcional: ID del servicio de hosting asociado, si aplica.
        public int? HostingId { get; set; }

        // El nombre original del archivo
        [Required]
        [MaxLength(256)]
        public string FileName { get; set; }

        // La clave (key) asignada en S3 (puede incluir prefijos o carpetas)
        [Required]
        public string FileKey { get; set; }

        // URL (o ETag) devuelta por S3, para referencia (opcional)
        public string S3Url { get; set; }

        // Fecha y hora en que se subió el archivo
        public DateTime UploadDate { get; set; }
    }
}

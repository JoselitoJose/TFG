// HostingPlatform.API/Models/User.cs
using System.ComponentModel.DataAnnotations;

namespace HostingPlatform.API.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string UserName { get; set; }

        [Required]
        [MaxLength(100)]
        public string Email { get; set; }

        // Campo para la contraseña (en producción, guarda un hash)
        [MaxLength(200)]
        public string? PasswordHash { get; set; }   // pongo que acepte null porque ahora lo gestiono con cognito

        // Espacio personal en S3 mediante un prefijo único que se asigna automáticamente tras el registro
        public string S3Prefix { get; set; }

    }
}

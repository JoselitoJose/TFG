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
        [Required]
        public string PasswordHash { get; set; }
    }
}

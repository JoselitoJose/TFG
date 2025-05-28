// Models/RegisterRequest.cs
using System.ComponentModel.DataAnnotations;

namespace HostingPlatform.API.AuthDTOs
{
    public class RegisterRequest
    {
        [RegularExpression("^[a-z0-9]+$", ErrorMessage = "El nombre de usuario sólo puede contener minúsculas y dígitos.")]
        public string UserName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
    }
}


using System.ComponentModel.DataAnnotations;

namespace HostingPlatform.API.Models
{
    public class LoginRequest
    {
        [Required]
        public string EmailOrUserName { get; set; }

        [Required]
        public string Password { get; set; }
    }
}

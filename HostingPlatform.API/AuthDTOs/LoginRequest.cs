using System.ComponentModel.DataAnnotations;

namespace HostingPlatform.API.AuthDTOs
{
    public class LoginRequest
    {
        [Required]
        public string EmailOrUserName { get; set; }

        [Required]
        public string Password { get; set; }
    }
}

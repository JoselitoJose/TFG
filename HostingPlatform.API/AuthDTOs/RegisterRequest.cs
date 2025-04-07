// Models/RegisterRequest.cs
namespace HostingPlatform.API.AuthDTOs
{
    public class RegisterRequest
    {
        public string UserName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
    }
}


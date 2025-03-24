using HostingPlatform.API.Models;
using HostingPlatform.API.Services;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace HostingPlatform.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;

        public AuthController(AuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var user = await _authService.ValidateUserAsync(request.EmailOrUserName, request.Password);
            if (user == null)
                return Unauthorized(new { message = "Credenciales inválidas" });

            var token = _authService.GenerateToken(user);
            var response = new AuthResponse
            {
                Token = token,
                UserName = user.UserName
            };

            return Ok(response);
        }

        // (Opcional) se puede agregar un endpoint para registrar usuarios
        //[HttpPost("register")]
        //public async Task<IActionResult> Register([FromBody] User newUser)
        //{
        //    // Lógica de registro
        //}
    }
}

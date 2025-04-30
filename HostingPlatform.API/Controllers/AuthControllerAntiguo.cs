
// HostingPlatform.API/Controllers/AuthController.cs
/*
using HostingPlatform.API.AuthDTOs;
using HostingPlatform.API.Models;
using HostingPlatform.API.Services;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

using HostingPlatform.API.Data;
using HostingPlatform.API.Models;
using HostingPlatform.API.AuthDTOs;
using Microsoft.EntityFrameworkCore;


namespace HostingPlatform.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;
        private readonly AppDbContext _context;
        private readonly AwsService _awsService;

        public AuthController(AppDbContext context, AuthService authService, AwsService awsService)
        {
            _context = context;
            _authService = authService;
            _awsService = awsService;
        }


        /////////////////////////////////////////////////////
        /////////////////////////////////////////////////////

        // Registro de usuario
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Verificar si ya existe el usuario o el email
            var existing = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == request.Email || u.UserName == request.UserName);
            if (existing != null)
            {
                return Conflict("Usuario o email ya existe");
            }

            // Crear nuevo usuario con un prefijo S3
            var newUser = new User
            {
                UserName = request.UserName,
                Email = request.Email,
                PasswordHash = request.Password, // En un proyecto real usar un hash
                S3Prefix = Guid.NewGuid().ToString() // Generar un GUID
            };

            _context.Users.Add(newUser);
            await _context.SaveChangesAsync();

            // Aquí creamos la carpeta vacía en S3
            try
            {
                await _awsService.CreateEmptyFolder(newUser.S3Prefix);
            }
            catch (Exception ex)
            {
                // Manejar el error o registrar un log. El usuario ya está creado en la BD,
                // pero falló la creación de la carpeta en S3.
                return StatusCode(500, $"Error creando carpeta en S3: {ex.Message}");
            }

            return Ok(new { Message = "Usuario registrado con éxito", UserId = newUser.Id });
        }


        /////////////////////////////////////////////////////
        /////////////////////////////////////////////////////

        // Login de usuario
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var user = await _context.Users.FirstOrDefaultAsync(u =>
                (u.Email == request.EmailOrUserName || u.UserName == request.EmailOrUserName) &&
                u.PasswordHash == request.Password);

            if (user == null)
            {
                return Unauthorized("Credenciales inválidas");
            }

            // Generar token JWT
            var token = _authService.GenerateToken(user);

            return Ok(new
            {
                token,
                userName = user.UserName,
                userId = user.Id
            });
        }


        // (Opcional) se puede agregar un endpoint para registrar usuarios
        //[HttpPost("register")]
        //public async Task<IActionResult> Register([FromBody] User newUser)
        //{
        //    // Lógica de registro
        //}
    }
}
*/
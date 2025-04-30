using HostingPlatform.API.AuthDTOs;
using HostingPlatform.API.Data;
using HostingPlatform.API.Models;
using HostingPlatform.API.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;
using Amazon.CognitoIdentityProvider.Model;

namespace HostingPlatform.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly CognitoAuthService _authService;
        private readonly AppDbContext _context;
        private readonly AwsService _awsService;

        public AuthController(
            AppDbContext context,
            CognitoAuthService authService,
            AwsService awsService)
        {
            _context = context;
            _authService = authService;
            _awsService = awsService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest req)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // 1) comprueba en tu BD local
            if (await _context.Users.AnyAsync(u => u.Email == req.Email || u.UserName == req.UserName))
                return Conflict("Usuario o email ya existe en la base de datos.");

            try
            {
                // 2) crea en Cognito
                await _authService.SignUpAsync(req.UserName, req.Email, req.Password);
            }
            catch (UsernameExistsException)
            {
                // ya existía en Cognito
                return Conflict("El usuario ya existe en Cognito.");
            }
            catch (Exception ex)
            {
                // otro fallo en Cognito
                return StatusCode(500, $"Error registrando en Cognito: {ex.Message}");
            }

            // 3) registra en BD local
            var u = new User
            {
                UserName = req.UserName,
                Email = req.Email,
                PasswordHash = null,
                S3Prefix = Guid.NewGuid().ToString()
            };
            _context.Users.Add(u);
            await _context.SaveChangesAsync();

            // 4) crea carpeta vacía en S3
            try
            {
                await _awsService.CreateEmptyFolder(u.S3Prefix);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error creando carpeta en S3: {ex.Message}");
            }

            return Ok(new { userId = u.Id });
        }




        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest req)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // 1) autentica en Cognito
            var result = await _authService.LoginAsync(req.EmailOrUserName, req.Password);

            // 2) trae tu BD para devolver ids y prefix
            var user = await _context.Users
                .FirstOrDefaultAsync(u =>
                   u.UserName == req.EmailOrUserName ||
                   u.Email == req.EmailOrUserName);
            if (user == null)
                return Unauthorized("Usuario no existe en BD");

            return Ok(new
            {
                idToken = result.IdToken,
                accessToken = result.AccessToken,
                refreshToken = result.RefreshToken,
                expiresIn = result.ExpiresIn,
                userId = user.Id,
                userName = user.UserName,
                s3Prefix = user.S3Prefix
            });
        }
    }
}

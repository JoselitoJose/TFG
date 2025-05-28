using HostingPlatform.API.AuthDTOs;
using HostingPlatform.API.Data;
using HostingPlatform.API.Models;
using HostingPlatform.API.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;
using Amazon.CognitoIdentityProvider.Model;
using Microsoft.AspNetCore.Authorization;

namespace HostingPlatform.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly CognitoAuthService _authService;
        private readonly AppDbContext _context;
        private readonly AwsService _awsService;
        private readonly CloudflareService _cloudflareService;
        private readonly IConfiguration _configuration;

        public AuthController(
            AppDbContext context,
            CognitoAuthService authService,
            AwsService awsService,
            CloudflareService cloudflareService,
            IConfiguration configuration
            )
        {
            _context = context;
            _authService = authService;
            _awsService = awsService;
            _cloudflareService = cloudflareService;
            _configuration = configuration;
        }


        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest req)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // 0) forzar a minúsculas por si se saltan el front
            req.UserName = req.UserName.ToLowerInvariant();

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
                // S3Prefix = Guid.NewGuid().ToString()
                S3Prefix = req.UserName.ToLower() // usar nombre de usuario como prefijo

            };
            _context.Users.Add(u);
            await _context.SaveChangesAsync();

            // 4) crea carpeta vacía en S3 y se añade un index inicial por defecto
            try
            {
                await _awsService.CreateUserRootFolderAsync(u.S3Prefix);
                //await _awsService.CreateEmptyFolder(u.S3Prefix);
            }
            catch (Exception ex)
            {
                // el usuario ya está en BD, pero no se creó bien en S3
                return StatusCode(500, $"Error creando carpeta en S3: {ex.Message}");
            }

            // 5) registrar index.html en la BD para que aparezca en el FileList
            var indexFile = new UserFile
            {
                UserId = u.Id,
                HostingId = null,
                FileName = "index.html",
                FileKey = $"{u.S3Prefix}/index.html",
                S3Url = "",                // opcionalmente podria generar una URL firmada
                UploadDate = DateTime.UtcNow
            };

            _context.UserFiles.Add(indexFile);
            await _context.SaveChangesAsync();

            // 6) Crear subdominio en Cloudflare
            try
            {
                await _cloudflareService.CreateUserSubdomainAsync(u.S3Prefix);
            }
            catch (Exception ex)
            {
                // Aquí verás el mensaje exacto de por qué Cloudflare falló
                return StatusCode(500, $"Error al crear subdominio en Cloudflare: {ex.Message}");
            }

            return Ok(new
            {
                userId = u.Id,
                subdomain = $"{u.S3Prefix}.{_configuration["Cloudflare:ZoneName"]}"
            });
        }




        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest req)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);


            // 1) Autentica en Cognito
            var result = await _authService.LoginAsync(req.EmailOrUserName, req.Password);

            // 2) Trae tu BD local
            var user = await _context.Users
                .FirstOrDefaultAsync(u =>
                   u.UserName == req.EmailOrUserName ||
                   u.Email == req.EmailOrUserName);
            if (user == null)
                return Unauthorized("Usuario no existe en BD");

            // 3) Comprueba grupo “Admins”
            var groups = await _authService.ListUserGroupsAsync(user.UserName);
            bool isAdmin = groups.Contains("Admins");

            // 4) Devuelve tokens  user info  flag isAdmin
            return Ok(new
            {
                idToken = result.IdToken,
                accessToken = result.AccessToken,
                refreshToken = result.RefreshToken,
                expiresIn = result.ExpiresIn,
                userId = user.Id,
                userName = user.UserName,
                s3Prefix = user.S3Prefix,
                isAdmin = isAdmin
            });
        }



        ///   Devuelve el perfil del usuario actual.  
        [Authorize]
        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            // 1) Obtenemos el username de Cognito de las claims
            var cognitoUsername = User.Identity?.Name;
            if (string.IsNullOrEmpty(cognitoUsername))
                return Unauthorized();

            // 2) Traemos los atributos de Cognito
            var cognitoUser = await _authService.AdminGetUserAsync(cognitoUsername);
            var emailAttr = cognitoUser.UserAttributes.FirstOrDefault(a => a.Name == "email")?.Value;
            var givenName = cognitoUser.UserAttributes.FirstOrDefault(a => a.Name == "given_name")?.Value;
            var familyName = cognitoUser.UserAttributes.FirstOrDefault(a => a.Name == "family_name")?.Value;

            // 3) Traemos nuestro user de BD local
            var localUser = await _context.Users
                .FirstOrDefaultAsync(u => u.UserName == cognitoUsername);
            if (localUser == null)
                return NotFound("Usuario no encontrado en BD local.");

            // 4) Armamos la respuesta
            var resp = new ProfileResponse
            {
                UserId = localUser.Id,
                UserName = localUser.UserName,
                Email = emailAttr ?? localUser.Email,
                FirstName = givenName,
                LastName = familyName,
                S3Prefix = localUser.S3Prefix
            };

            return Ok(resp);
        }


        ///   Actualiza email, nombres y apellido en Cognito y BD local.  
        [Authorize]
        [HttpPut("profile")]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileRequest req)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // 1) Username de Cognito en token
            var cognitoUsername = User.Identity?.Name;
            if (string.IsNullOrEmpty(cognitoUsername))
                return Unauthorized();

            // 2) Actualizamos atributos en Cognito
            var attrs = new List<AttributeType>
            {
                new() { Name = "email",       Value = req.Email },
                new() { Name = "given_name",  Value = req.FirstName ?? string.Empty },
                new() { Name = "family_name", Value = req.LastName  ?? string.Empty }
            };
            try
            {
                await _authService.AdminUpdateUserAttributesAsync(cognitoUsername, attrs);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error actualizando en Cognito: {ex.Message}");
            }

            // 3) Actualizamos en BD local (solo email y username si difieren)
            var localUser = await _context.Users
                .FirstOrDefaultAsync(u => u.UserName == cognitoUsername);
            if (localUser == null)
                return NotFound("Usuario no existe en BD local.");

            localUser.Email = req.Email;
            localUser.UserName = req.UserName; // si permites cambiar el username local también
            _context.Users.Update(localUser);
            await _context.SaveChangesAsync();

            return NoContent();
        }

    }
}

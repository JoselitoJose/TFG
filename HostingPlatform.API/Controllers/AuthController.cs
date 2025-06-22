using HostingPlatform.API.Data;
using HostingPlatform.API.Helpers;
using HostingPlatform.API.Models;
using HostingPlatform.API.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Text.RegularExpressions;

namespace HostingPlatform.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly CognitoAuthService _authService;
        private readonly AppDbContext _context;
        private readonly AwsService _awsService;
        private readonly CloudflareService _cloudflare;
        private readonly IConfiguration _config;


        public AuthController(
            AppDbContext context,
            CognitoAuthService authService,
            AwsService awsService,
            CloudflareService cloudflareService,
            IConfiguration config)
        {
            _context = context;
            _authService = authService;
            _awsService = awsService;
            _cloudflare = cloudflareService;
            _config = config;
        }




        //  /api/Auth/login    redirige al Hosted UI de Cognito
        [HttpGet("login")]
        public IActionResult Login(string returnUrl = "http://localhost:4200/dashboard")
        {
            var props = new AuthenticationProperties { RedirectUri = returnUrl };
            return Challenge(props, OpenIdConnectDefaults.AuthenticationScheme);
        }


        //  /api/Auth/register   Hosted UI con hint “signup”
        [HttpGet("register")]
        public IActionResult Register(string returnUrl = "http://localhost:4200/dashboard")
        {
            var props = new AuthenticationProperties { RedirectUri = returnUrl };
            // Marca esta petición como “signup”
            props.Items["screen_hint"] = "signup";
            return Challenge(props, OpenIdConnectDefaults.AuthenticationScheme);
        }



        [HttpGet("callback")]
        public IActionResult Callback()
        {
            return Redirect("http://localhost:4200/dashboard");
        }

        /*
        // Cognito redirige aquí con el código. Provisionamos el usuario si es el primer login.
        [HttpGet("callback")]
        public async Task<IActionResult> Callback()
        {
            // 1) extraer username de las claims
            var username = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                        ?? User.Identity?.Name;
            if (string.IsNullOrEmpty(username))
                return Unauthorized();

            // 2) provisionar en BD local si no existe
            var local = await _context.Users
                             .FirstOrDefaultAsync(u => u.UserName == username);
            if (local == null)
            {
                var email = User.Claims
                              .FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value
                            ?? throw new InvalidOperationException("Email missing");

                local = new User
                {
                    UserName = username,
                    Email = email,
                    PasswordHash = null,
                    S3Prefix = username.ToLowerInvariant()
                };
                _context.Users.Add(local);
                await _context.SaveChangesAsync();

                // carpeta + index en S3
                await _awsService.CreateUserRootFolderAsync(local.S3Prefix);

                var bucket = _config["AWS:S3BucketName"];
                // registrar index en BD
                var index = new UserFile
                {
                    UserId = local.Id,
                    FileName = "index.html",
                    FileKey = $"{local.S3Prefix}/index.html",
                    S3Url = $"https://{bucket}.s3.amazonaws.com/{Uri.EscapeDataString(local.S3Prefix)}/index.html",
                    UploadDate = DateTime.UtcNow
                };
                _context.UserFiles.Add(index);
                await _context.SaveChangesAsync();

                // subdominio en Cloudflare
                await _cloudflare.CreateUserSubdomainAsync(local.S3Prefix);
            }

            // 3) devolver al front-end
            //return LocalRedirect("/");
            return Redirect("http://localhost:4200/dashboard");
        }
        */



        //  /api/Auth/logout   cierra cookie y cierra sesión en Cognito
        // POST  api/Auth/logout
        [HttpGet("logout")]
        [Authorize]
        public async Task<IActionResult> Logout([FromQuery] string returnUrl = "/")
        {
            // 1) elimina cookie local
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);

            // 2) construye la URL de Cognito
            var clientId = _config["Cognito:AppClientId"]!;
            var domain = $"https://{_config["Cognito:Domain"]!}";

            // aquí comprobamos si returnUrl es absoluto o relativo
            string redirectUri;
            if (Uri.IsWellFormedUriString(returnUrl, UriKind.Absolute))
            {
                redirectUri = returnUrl;
            }
            else
            {
                redirectUri = $"{Request.Scheme}://{Request.Host}{returnUrl}";
            }

            var spaUrl = returnUrl?.TrimEnd('/') + "/";
            var logoutUrl = CognitoUrls.Logout(clientId, domain, spaUrl);
            return Redirect(logoutUrl);

            // 3) redirige al navegador
            return Redirect(logoutUrl);
        }







        //  /api/Auth/profile  (igual que antes)
        [Authorize]
        [HttpGet("profile")]
        public async Task<IActionResult> Profile()
        {
            // 1) Primero, extraemos el nombre de usuario de Cognito:
            //    intentamos cognito:username, preferred_username o sub como fallback.
            var username = User.FindFirst("cognito:username")?.Value
                        ?? User.FindFirst("preferred_username")?.Value
                        ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                        ?? throw new InvalidOperationException("Username missing");

            // 2) Cargamos el usuario de nuestra BD local
            var local = await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.UserName == username);

            if (local == null)
                return Unauthorized("Usuario no encontrado en la base de datos.");

            // 3) Opcional: obtenemos sus grupos desde Cognito
            var groups = await _authService.GetUserGroupsAsync(username);
            var isAdmin = groups.Contains("Admin");

            // 4) Construimos la respuesta
            var email = User.FindFirst(ClaimTypes.Email)?.Value
                        ?? throw new InvalidOperationException("Email missing");

            return Ok(new
            {
                userId = local.Id,
                userName = local.UserName,
                email,
                s3Prefix = local.S3Prefix,
                isAdmin,
                groups
            });
        }


        // GET api/Auth/validate  
        // Devuelve 204 si hay cookie válida, 401 si no  
        [Authorize]
        [HttpGet("validate")]
        public IActionResult Validate()
            => NoContent();


    }


}

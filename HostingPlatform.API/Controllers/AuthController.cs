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
        private readonly ILogger<AuthController> _logger;


        public AuthController(
            AppDbContext context,
            CognitoAuthService authService,
            AwsService awsService,
            CloudflareService cloudflareService,
            IConfiguration config,
            ILogger<AuthController> logger)
        {
            _context = context;
            _authService = authService;
            _awsService = awsService;
            _cloudflare = cloudflareService;
            _config = config;
            _logger = logger;
        }



        [AllowAnonymous]
        [HttpGet("health")]
        public IActionResult Health() => Ok(new { status = "Up" });



        //  /api/Auth/login    redirige al Hosted UI de Cognito
        [HttpGet("login")]
        public IActionResult Login(string returnUrl = "https://hostingtfg.me/dashboard")
        {
            var props = new AuthenticationProperties { RedirectUri = returnUrl };
            return Challenge(props, OpenIdConnectDefaults.AuthenticationScheme);
        }


        //  /api/Auth/register   Hosted UI con hint “signup”
        [HttpGet("register")]
        public IActionResult Register(string returnUrl = "https://hostingtfg.me/dashboard")
        {
            var props = new AuthenticationProperties { RedirectUri = returnUrl };
            // Marca esta petición como “signup”
            props.Items["screen_hint"] = "signup";
            return Challenge(props, OpenIdConnectDefaults.AuthenticationScheme);
        }


/*
        [HttpGet("callback")]
        public IActionResult Callback()
        {
            return Redirect("https://hostingtfg.me/dashboard");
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
            await HttpContext.SignOutAsync(OpenIdConnectDefaults.AuthenticationScheme);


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




        // DELETE api/Auth/account
        // 1. Se valida cookie -> se obtiene username
        // 2. Se cargan datos locales (User + UserFiles)
        // 3. Se eliminan recursos externos (S3, Cloudflare, Cognito; los fallos se loguean)
        // 4. Se borra todo en BD dentro de una transacción
        // 5. Se cierra la cookie y se devuelve 204
        [Authorize]
        [HttpDelete("account")]
        public async Task<IActionResult> DeleteAccount()
        {
            var username = User.FindFirst("cognito:username")?.Value
                        ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                        ?? User.Identity?.Name;
            if (string.IsNullOrWhiteSpace(username))
                return Unauthorized();

            
            var user = await _context.Users
              .FirstOrDefaultAsync(u => u.UserName == username);

            if (user == null) return Unauthorized();

            // cargar la colección aparte
            var files = await _context.UserFiles
                           .Where(f => f.UserId == user.Id)
                           .ToListAsync();

            /* --- eliminación en servicios externos --- */
            try { await _awsService.DeletePrefixAsync(user.S3Prefix.TrimEnd('/') + "/"); }
            catch (Exception ex) { _logger.LogWarning(ex, "S3 cleanup"); }

            try { await _cloudflare.DeleteUserSubdomainAsync(user.S3Prefix); }
            catch (Exception ex) { _logger.LogWarning(ex, "Cloudflare cleanup"); }

            try { await _authService.DeleteUserAsync(username); }
            catch (Exception ex) { _logger.LogWarning(ex, "Cognito cleanup"); }

            /* --- borrar de la BD en transacción --- */
            using var tx = await _context.Database.BeginTransactionAsync();
            _context.UserFiles.RemoveRange(files);   
            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            await tx.CommitAsync();

            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return NoContent();   // 204
        }


    }

}

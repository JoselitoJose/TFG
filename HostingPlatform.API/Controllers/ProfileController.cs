// Controllers/ProfileController.cs
using HostingPlatform.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace HostingPlatform.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // obliga a tener un JWT válido
    public class ProfileController : ControllerBase
    {
        private readonly CognitoAuthService _authService;

        public ProfileController(CognitoAuthService authService)
        {
            _authService = authService;
        }

        // GET api/profile
        [HttpGet]
        public async Task<IActionResult> GetProfile()
        {
            // Extrae el usuario logueado del JWT
            var username = User.FindFirst(ClaimTypes.Name)?.Value
                        ?? User.FindFirst("username")?.Value
                        ?? throw new System.Exception("No se encontró el nombre de usuario en el token");

            var res = await _authService.AdminGetUserAsync(username);

            // Devuelve sólo los atributos como un diccionario
            var dict = res.UserAttributes.ToDictionary(a => a.Name, a => a.Value);
            return Ok(dict);
        }

        // PUT api/profile
        [HttpPut]
        public async Task<IActionResult> UpdateProfile([FromBody] System.Collections.Generic.Dictionary<string, string> updates)
        {
            var username = User.FindFirst(ClaimTypes.Name)?.Value
                        ?? User.FindFirst("username")?.Value;

            // Transforma el payload a AttributeType
            var attrs = updates
                .Select(kv => new Amazon.CognitoIdentityProvider.Model.AttributeType
                {
                    Name = kv.Key,
                    Value = kv.Value
                })
                .ToList();

            await _authService.AdminUpdateUserAttributesAsync(username, attrs);
            return NoContent();
        }
    }
}

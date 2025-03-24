using HostingPlatform.API.Data;
using HostingPlatform.API.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Linq;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;



namespace HostingPlatform.API.Services
{
    public class AuthService
    {
        private readonly IConfiguration _config;
        private readonly AppDbContext _context;

        public AuthService(IConfiguration config, AppDbContext context)
        {
            _config = config;
            _context = context;
        }

        // Validación simple de usuario (en producción, compara el hash)
        public async Task<User> ValidateUserAsync(string emailOrUserName, string password)
        {
            // Se asume que PasswordHash contiene la contraseña en texto plano para simplificar.
            // En producción, utiliza hash y compara adecuadamente.
            var user = _context.Users.FirstOrDefault(u =>
                (u.Email == emailOrUserName || u.UserName == emailOrUserName)
                && u.PasswordHash == password);

            return await Task.FromResult(user);
        }

        // Genera el token JWT
        public string GenerateToken(User user)
        {
            var jwtSection = _config.GetSection("Jwt");
            var secretKey = jwtSection.GetValue<string>("SecretKey");
            var issuer = jwtSection.GetValue<string>("Issuer");
            var audience = jwtSection.GetValue<string>("Audience");

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.UserName),
                new Claim("userId", user.Id.ToString())
            };

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: System.DateTime.UtcNow.AddHours(2),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}

// HostingPlatform.API/Controllers/DatabaseTestController.cs
// Esto un es controlador para probar la conexión a la base de datos
using HostingPlatform.API.Data;
using HostingPlatform.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace HostingPlatform.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DatabaseTestController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DatabaseTestController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("now")]
        public async Task<IActionResult> GetCurrentTime()
        {
            // Ejecuta una consulta simple para obtener el tiempo o hora actual desde PostgreSQL
            var result = await _context.Set<TimeResponse>()
                .FromSqlRaw("SELECT NOW() AS CurrentTime")
                .ToListAsync();

            return Ok(result.FirstOrDefault());
        }
    }
}

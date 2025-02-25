// HostingPlatform.API/Data/AppDbContext.cs
using Microsoft.EntityFrameworkCore;
using HostingPlatform.API.Models;

namespace HostingPlatform.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // Se declara un DbSet para la consulta de tiempo, que no se mapeará a una tabla real.
        public DbSet<TimeResponse> TimeResponses { get; set; }
    }
}

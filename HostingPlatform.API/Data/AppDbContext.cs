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

        // Ejemplo: Tabla de Usuarios
        public DbSet<User> Users { get; set; }

       // tabla para los archivos subidos
       public DbSet<UserFile> UserFiles { get; set; }


        

        // Otras entidades que cree
        // public DbSet<HostingConfig> HostingConfigs { get; set; }



        // Se declara un DbSet para la consulta de tiempo, que no se mapeará a una tabla real.
        public DbSet<TimeResponse> TimeResponses { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configura TimeResponse como una entidad sin clave (keyless)
            modelBuilder.Entity<TimeResponse>().HasNoKey();
        }
    }
}

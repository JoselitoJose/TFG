using HostingPlatform.API.Data;
using Microsoft.EntityFrameworkCore;
using HostingPlatform.API.Services;

var builder = WebApplication.CreateBuilder(args);


// Registrar el DbContext con PostgreSQL
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Agrega servicios al contenedor.
builder.Services.AddControllers();
builder.Services.AddScoped<UserFileRepository>(); //para repositorios de archivos de usuarios
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
// Registra AwsService en el contenedor de dependencias.
//      Singleton: Se crea una única instancia de AwsService para toda la aplicación. Útil si no necesitas recrear el servicio por cada solicitud
builder.Services.AddSingleton<AwsService>();

var app = builder.Build();

// Configuración del pipeline HTTP.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();

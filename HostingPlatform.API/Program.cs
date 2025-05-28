using Amazon;
using Amazon.CognitoIdentityProvider;
using Amazon.Runtime;
using HostingPlatform.API.Data;
using HostingPlatform.API.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Net.Http.Headers;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// 1. Leer credenciales y región desde appsettings.json
var awsSection = builder.Configuration.GetSection("AWS");
string accessKey = awsSection["AccessKey"]!;
string secretKey = awsSection["SecretKey"]!;
string regionName = awsSection["Region"]!;
var regionEndpoint = RegionEndpoint.GetBySystemName(regionName);

// 2. Registrar el cliente de Cognito con credenciales explícitas
builder.Services.AddSingleton<IAmazonCognitoIdentityProvider>(sp =>
    new AmazonCognitoIdentityProviderClient(
        new BasicAWSCredentials(accessKey, secretKey),
        regionEndpoint
    )
);

// 3. Registrar tu wrapper de Cognito
builder.Services.AddScoped<CognitoAuthService>();

// 4. Registrar DbContext y otros servicios
builder.Services.AddDbContext<AppDbContext>(opts =>
    opts.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))
);
builder.Services.AddScoped<UserFileRepository>();
builder.Services.AddSingleton<AwsService>();

builder.Services.AddControllers();
builder.Services.AddScoped<CognitoAuthService>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 5. Configurar JWT Bearer usando el Discovery Endpoint de Cognito
var cognitoSection = builder.Configuration.GetSection("Cognito");
string userPoolId = cognitoSection["UserPoolId"]!;
string appClientId = cognitoSection["AppClientId"]!;
builder.Services
  .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
  .AddJwtBearer(options =>
  {
      options.Authority = $"https://cognito-idp.{regionName}.amazonaws.com/{userPoolId}";
      options.Audience = appClientId;
      options.RequireHttpsMetadata = false;  // sólo para desarrollo
      options.TokenValidationParameters = new TokenValidationParameters
      {
          ValidateIssuer = true,
          ValidIssuer = options.Authority,
          ValidateAudience = true,
          ValidAudience = appClientId,
          ValidateLifetime = true,
          RequireSignedTokens = true
      };
  });

// 6. CORS para tu Angular
builder.Services.AddCors(o => o.AddPolicy("AllowAngular", p =>
    p.WithOrigins("http://localhost:4200")
     .AllowAnyHeader()
     .AllowAnyMethod()
));


// 7) Configurar HttpClient para Cloudflare
builder.Services.AddHttpClient<CloudflareService>(client =>
{
    client.BaseAddress = new Uri("https://api.cloudflare.com/client/v4/");
    client.DefaultRequestHeaders.Authorization =
        new AuthenticationHeaderValue("Bearer",
            builder.Configuration["Cloudflare:ApiToken"]);
    client.DefaultRequestHeaders.Accept
        .Add(new MediaTypeWithQualityHeaderValue("application/json"));
});

builder.Services.AddAuthorization();

var app = builder.Build();

app.UseCors("AllowAngular");

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

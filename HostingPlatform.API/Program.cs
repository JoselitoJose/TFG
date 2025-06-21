using Amazon;
using Amazon.CognitoIdentityProvider;
using Amazon.Runtime;
using Amazon.Runtime.Internal.Util;
using HostingPlatform.API.Data;
using HostingPlatform.API.Models;
using HostingPlatform.API.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;
using System.Net.Http.Headers;
using static System.Net.WebRequestMethods;
using System.Security.Claims;




var builder = WebApplication.CreateBuilder(args);
Microsoft.IdentityModel.Logging.IdentityModelEventSource.ShowPII = true;


// — CORS para Angular en localhost —
builder.Services.AddCors(o => o.AddPolicy("AllowAngular", p => p
    .WithOrigins("http://localhost:4200", "https://localhost:4200")
    .AllowAnyHeader()
    .AllowAnyMethod()
    .AllowCredentials()
));


// — AWS & EF Core —
var aws = builder.Configuration.GetSection("AWS");
var creds = new BasicAWSCredentials(aws["AccessKey"]!, aws["SecretKey"]!);
var region = RegionEndpoint.GetBySystemName(aws["Region"]!);

builder.Services.AddSingleton<IAmazonCognitoIdentityProvider>(sp
  => new AmazonCognitoIdentityProviderClient(creds, region));

builder.Services.AddDbContext<AppDbContext>(o
  => o.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<CognitoAuthService>();
builder.Services.AddSingleton<AwsService>();
builder.Services.AddHttpClient<CloudflareService>(c =>
{
    c.BaseAddress = new Uri("https://api.cloudflare.com/client/v4/");
    c.DefaultRequestHeaders.Authorization =
      new AuthenticationHeaderValue("Bearer", builder.Configuration["Cloudflare:ApiToken"]);
    c.DefaultRequestHeaders.Accept.Add(
      new MediaTypeWithQualityHeaderValue("application/json"));
});

// — Swagger & Controllers —
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddControllers();





// --- OpenID Connect (Cognito Hosted UI) ---
string regionCog = builder.Configuration["Cognito:Region"];
string userPoolId = builder.Configuration["Cognito:UserPoolId"];
string clientId = builder.Configuration["Cognito:AppClientId"];
var hostedDomain = builder.Configuration["Cognito:Domain"];

builder.Services.AddAuthentication(options =>
{
    // Cookies para mantener la sesión local
    options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    // OIDC como esquema de challenge
    options.DefaultChallengeScheme = OpenIdConnectDefaults.AuthenticationScheme;
})
.AddCookie(opt =>
{
    opt.Cookie.Name = ".AspNetCore.Cognito";
    opt.Cookie.SameSite = SameSiteMode.None;
    opt.Cookie.SecurePolicy = CookieSecurePolicy.Always;

    // Evita el redirect HTML→login, responde 401/403
    opt.Events.OnRedirectToLogin = ctx => {
        ctx.Response.StatusCode = 401;
        return Task.CompletedTask;
    };
    opt.Events.OnRedirectToAccessDenied = ctx => {
        ctx.Response.StatusCode = 403;
        return Task.CompletedTask;
    };
})
.AddOpenIdConnect(OpenIdConnectDefaults.AuthenticationScheme, options =>
{
    // 1) Señalamos el Hosted UI como authority
    options.Authority = $"https://cognito-idp.{regionCog}.amazonaws.com/{userPoolId}";
    options.MetadataAddress = $"{options.Authority}/.well-known/openid-configuration";

    options.ClientId = clientId;
    options.ResponseType = "code";
    options.GetClaimsFromUserInfoEndpoint = true;

    options.ClaimActions.DeleteClaim(ClaimTypes.NameIdentifier);
    options.ClaimActions.MapJsonKey(ClaimTypes.NameIdentifier, "cognito:username");
    //options.ClaimActions.MapJsonKey("sub", "sub");

    options.UsePkce = true;
    options.RequireHttpsMetadata = true;

    // 2) Los scopes que vas a pedir
    options.Scope.Clear();
    options.Scope.Add("openid");
    options.Scope.Add("profile");
    options.Scope.Add("email");

    // 3) Guardar el id_token / access_token en la cookie
    options.SaveTokens = true;

    // 4) Rutas de callback (coincide con tus URLs configuradas en Cognito)
    //options.CallbackPath = "/signin-cognito";
    options.CallbackPath = "/api/Auth/callback";  
    options.SignedOutCallbackPath = "/signout-cognito";


    // 5) Validaciones de tokens
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidIssuer = options.Authority,
        ValidateAudience = true,
        ValidAudience = options.ClientId
    };


    // 6) Eventos para redirigir al dashboard SPA
    options.Events = new OpenIdConnectEvents
    {
              // Una vez validado el token, entramos aquí y provisionamos al usuario
      OnTokenValidated = async ctx =>
      {
            var http = ctx.HttpContext;
        var svc = http.RequestServices;
        var db = svc.GetRequiredService<AppDbContext>();
        var aws = svc.GetRequiredService<AwsService>();
        var cf = svc.GetRequiredService<CloudflareService>();
        
        // nombre de usuario de Cognito
        var username = ctx.Principal.FindFirst(ClaimTypes.NameIdentifier)?.Value
                       ?? ctx.Principal.Identity!.Name!;
        
        // Si no existe en tu BD local, lo creas (misma lógica de tu antiguo Callback)
        if (!await db.Users.AnyAsync(u => u.UserName == username))
                {
        var email = ctx.Principal.FindFirst(ClaimTypes.Email)?.Value
                              ?? throw new InvalidOperationException("Email missing");
        
        var u = new User
        {
            UserName = username,
            Email = email,
            PasswordHash = null,
            S3Prefix = username.ToLowerInvariant()
                  };
        db.Users.Add(u);
        await db.SaveChangesAsync();
        
                  // crea carpeta en S3  fichero index
        await aws.CreateUserRootFolderAsync(u.S3Prefix);
        db.UserFiles.Add(new UserFile
        {
            UserId = u.Id,
            FileName = "index.html",
            FileKey = $"{u.S3Prefix}/index.html",
            UploadDate = DateTime.UtcNow
                  });
        await db.SaveChangesAsync();
        
                  // subdominio Cloudflare
        await cf.CreateUserSubdomainAsync(u.S3Prefix);
                }
          },



        // ya NO redirigimos aquí; dejamos que el pipeline continúe
        OnRedirectToIdentityProvider = ctx =>
        {
            ctx.ProtocolMessage.RedirectUri =
                $"{ctx.Request.Scheme}://{ctx.Request.Host}{ctx.Options.CallbackPath}";
            return Task.CompletedTask;
        }
        /*,
         OnRedirectToIdentityProviderForSignOut = ctx =>
         {
             ctx.ProtocolMessage.PostLogoutRedirectUri = "http://localhost:4200/";
             return Task.CompletedTask;
         }*/
    };
});

builder.Services.AddAuthorization();

var app = builder.Build();
app.UseHttpsRedirection();
app.UseRouting(); //nuevo

app.UseCors("AllowAngular");

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCookiePolicy();

//app.MapGet("/", () => "¡Hola mundo!").RequireAuthorization();

// Endpoint para desencadenar el sign-out
app.MapGet("/logout", async (HttpContext ctx) =>
{
    await ctx.SignOutAsync(OpenIdConnectDefaults.AuthenticationScheme);
    await ctx.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
});

app.Run();

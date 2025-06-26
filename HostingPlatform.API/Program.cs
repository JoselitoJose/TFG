using Amazon;
using Amazon.CognitoIdentityProvider;
using Amazon.Runtime;
using HostingPlatform.API.Data;
using HostingPlatform.API.Helpers;
using HostingPlatform.API.Models;
using HostingPlatform.API.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Net.Http.Headers;
using System.Security.Claims;
using Microsoft.AspNetCore.HttpOverrides;



var builder = WebApplication.CreateBuilder(args);
builder.WebHost.ConfigureKestrel(options =>
{
    // HTTP
    options.ListenAnyIP(5000);

/*    // HTTPS con tu certificado de Origin CA
    options.ListenAnyIP(443, listenOpts =>
    {
        listenOpts.UseHttps(
            "/etc/ssl/cloudflare/hostingtfg-origin.pem",
            "/etc/ssl/cloudflare/hostingtfg-origin.key"
        );
    });
*/
});

Microsoft.IdentityModel.Logging.IdentityModelEventSource.ShowPII = true;


// — CORS para Angular en localhost —
builder.Services.AddCors(o => o.AddPolicy("AllowAngular", p => p
    .WithOrigins(
       "http://localhost:4200", 
       "https://localhost:4200",
       "https://hostingtfg.me",         // <--- nuevo
       "https://www.hostingtfg.me",     // <--- nuevo
       "https://api.hostingtfg.me",      // <--- si algún cliente llama desde aquí
       "https://auth.hostingtfg.me"
    )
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


var logger = builder.Logging.Services.BuildServiceProvider()
                 .GetRequiredService<ILogger<Program>>();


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
   // options.Authority = $"https://{hostedDomain}";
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
        ValidIssuer =  options.Authority, // issuer real del token
        ValidateAudience = true,
        ValidAudience = options.ClientId
    };

    options.CorrelationCookie.SameSite = SameSiteMode.None;
    options.CorrelationCookie.SecurePolicy = CookieSecurePolicy.Always;

    options.NonceCookie.SameSite = SameSiteMode.None;
    options.NonceCookie.SecurePolicy = CookieSecurePolicy.Always;

    //   TIMER más corto → menos cookies “viejas”
    options.NonceCookie.MaxAge = TimeSpan.FromMinutes(20);
    options.CorrelationCookie.MaxAge = TimeSpan.FromMinutes(20);

    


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

          var emailClaim = ctx.Principal.FindFirst(ClaimTypes.Email)?.Value;
          var preferredClaim = ctx.Principal.FindFirst("preferred_username")?.Value;
          var cognitoUsername = ctx.Principal.FindFirst("cognito:username")?.Value;

          string rawUsername = preferredClaim                                // (1) si existe
                             ?? cognitoUsername                               // (2) GUID / alias
                             ?? emailClaim?.Split('@')[0]!;                   // (3) parte local
          if (string.IsNullOrWhiteSpace(rawUsername))
              throw new InvalidOperationException("No username in token.");

          var prefix = StringHelpers.ToSlug(rawUsername);                     // slug ⇒ s3 & DNS

          // evita colisiones: si ya existe “nombre”, añade -1, -2, …
          var originalPrefix = prefix;
          int suffix = 1;
          while (await db.Users.AnyAsync(u => u.S3Prefix == prefix))
              prefix = $"{originalPrefix}-{suffix++}";

          // ------ creación del usuario (sólo si es nuevo) ------
          if (!await db.Users.AnyAsync(u => u.UserName == rawUsername))
          {
              var u = new User
              {
                  UserName = rawUsername,
                  Email = emailClaim!,
                  S3Prefix = prefix
              };
              db.Users.Add(u);
              await db.SaveChangesAsync();

              // 1. carpeta + index en S3
              var awsSvc = svc.GetRequiredService<AwsService>();
              await awsSvc.CreateUserRootFolderAsync(prefix);

              // 2. fila index.html
              var bucket = svc.GetRequiredService<IConfiguration>()["AWS:S3BucketName"];
              db.UserFiles.Add(new UserFile
              {
                  UserId = u.Id,
                  FileName = "index.html",
                  FileKey = $"{prefix}/index.html",
                  S3Url = $"https://{bucket}.s3.amazonaws.com/{Uri.EscapeDataString(prefix)}/index.html",
                  UploadDate = DateTime.UtcNow
              });
              await db.SaveChangesAsync();

              // 3. subdominio Cloudflare
              await cf.CreateUserSubdomainAsync(prefix);
          }
      },
        // ya NO redirigimos aquí; dejamos que el pipeline continúe
        OnRedirectToIdentityProvider = ctx =>
        {

            // OBLIGAMOS a https://api.hostingtfg.me/api/Auth/callback
            var host = ctx.Request.Host.Value;            // "api.hostingtfg.me"
            var isLocal = host.Contains("localhost"); 
            var scheme = isLocal ? "http" : "https";
            var uri    = $"{scheme}://{host}{ctx.Options.CallbackPath}";
            ctx.ProtocolMessage.RedirectUri =
                 $"https://{host}{ctx.Options.CallbackPath}";
            
           //ctx.ProtocolMessage.RedirectUri =
              //   $"https://{host}{ctx.Options.CallbackPath}";

           // if (ctx.Properties.Items.TryGetValue("screen_hint", out var screenHint))
           // {
           //     ctx.ProtocolMessage.SetParameter("screen_hint", screenHint);
           // }
            var cookies = ctx.HttpContext.Request.Cookies.Keys
                .Where(k => k.StartsWith(".AspNetCore.Correlation.") ||
                            k.StartsWith(".AspNetCore.OpenIdConnect.Nonce."));
            foreach (var c in cookies)
                ctx.HttpContext.Response.Cookies.Delete(c);

           // var host = ctx.Request.Host.Host;            // "api.hostingtfg.me"
            //ctx.ProtocolMessage.RedirectUri =
            //    $"https://{host}{ctx.Options.CallbackPath}";

            logger.LogInformation("RedirectUri → {RedirectUri}", uri);
            return Task.CompletedTask;
            /*
            ctx.ProtocolMessage.RedirectUri =
                $"{ctx.Request.Scheme}://{ctx.Request.Host}{ctx.Options.CallbackPath}";
            return Task.CompletedTask;
            */
        },
         OnRedirectToIdentityProviderForSignOut = ctx =>
         {
            // OBLIGAMOS a https://hostingtfg.me/signout-cognito
            var host = ctx.Request.Host.Host;            // "hostingtfg.me" en UI
            ctx.ProtocolMessage.PostLogoutRedirectUri =
                 $"https://{host}{ctx.Options.SignedOutCallbackPath}";
            return Task.CompletedTask;
         
        }
    };
});

builder.Services.AddAuthorization();

var app = builder.Build();

app.UseForwardedHeaders(new ForwardedHeadersOptions
{
    ForwardedHeaders =
        ForwardedHeaders.XForwardedProto | ForwardedHeaders.XForwardedHost,
    // Con Cloudflare las IP cambian, así que vaciamos las listas
    KnownNetworks = { },
    KnownProxies = { }
});

/*
app.Use((ctx,next)=>{
    // Cloudflare siempre envía X-Forwarded-Proto: https
    ctx.Request.Scheme = ctx.Request.Headers["X-Forwarded-Proto"];
    return next();
});
*/

app.UseHttpsRedirection();
app.UseRouting(); //nuevo

app.UseCors("AllowAngular");

app.UseAuthentication();
app.UseAuthorization();
app.UseEndpoints(endpoints =>
{
    endpoints.MapControllerRoute(
        name: "default",
        pattern: "api/{controller}/{action=Index}/{id?}");
});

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

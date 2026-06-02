using System.Security.Claims;
using System.Text;
using JwtAuthDemo.Application.DTOs;
using JwtAuthDemo.Application.Options;
using JwtAuthDemo.Application.Services;
using JwtAuthDemo.Infrastructure;
using JwtAuthDemo.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// Bind Jwt settings once; both signing (Infrastructure) and validation (here)
// read the same values.
builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection(JwtSettings.SectionName));
var jwtSettings = builder.Configuration.GetSection(JwtSettings.SectionName).Get<JwtSettings>()!;

// Application + Infrastructure wiring (Clean Architecture composition root).
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddInfrastructure(builder.Configuration);

// Validate incoming JWTs.
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtSettings.Issuer,
            ValidateAudience = true,
            ValidAudience = jwtSettings.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Key)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization();

var app = builder.Build();

// Create the SQL Server database (via LocalDB) and seed demo users.
await DbSeeder.InitialiseAsync(app.Services);

app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/api/public", () => new { message = "This is public. Anyone can call it." });

app.MapPost("/api/register", async (RegisterRequest req, IAuthService auth) =>
{
    var result = await auth.RegisterAsync(req);
    return result is null
        ? Results.Conflict(new { error = "Username already exists." })
        : Results.Ok(result);
});

app.MapPost("/api/login", async (LoginRequest req, IAuthService auth) =>
{
    var result = await auth.LoginAsync(req);
    return result is null ? Results.Unauthorized() : Results.Ok(result);
});

app.MapGet("/api/secure", [Authorize] (ClaimsPrincipal user) =>
    new
    {
        message = $"Hello {user.Identity?.Name}, your token is valid.",
        role = user.FindFirstValue(ClaimTypes.Role)
    });

app.MapGet("/api/admin", [Authorize(Roles = "Admin")] () =>
    new { message = "Welcome Admin. You see this only because your role is Admin." });

app.Run();

using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Application.Abstractions;
using Application.Configuration;
using Infrastructure.Configuration;
using Infrastructure.Persistence.Context;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Presentation.Endpoints;
using Presentation.Exceptions;
using Presentation.Security;

var builder = WebApplication.CreateBuilder(args);

var claveSecreta = builder.Configuration["Jwt:ClaveSecreta"] ?? builder.Configuration["ClaveSecreta"];
if (string.IsNullOrWhiteSpace(claveSecreta) || claveSecreta.Length < 32)
    throw new InvalidOperationException("Falta configurar 'Jwt:ClaveSecreta' con al menos 32 caracteres.");

var emisor = builder.Configuration["Jwt:Emisor"] ?? "PrepappApi";
var audiencia = builder.Configuration["Jwt:Audiencia"] ?? "PrepappClientes";

builder.Services.AddOpenApi();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IUsuarioActual, UsuarioActual>();
builder.Services.AddScoped<IEntornoAplicacion, EntornoAplicacion>();
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = emisor,
            ValidAudience = audiencia,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(claveSecreta)),
            ClockSkew = TimeSpan.Zero
        };

        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = async context =>
            {
                var sub = context.Principal?.FindFirstValue(ClaimTypes.NameIdentifier)
                    ?? context.Principal?.FindFirstValue(JwtRegisteredClaimNames.Sub);
                var versionTexto = context.Principal?.FindFirstValue("version_token");

                if (!Guid.TryParse(sub, out var usuarioId) || !int.TryParse(versionTexto, out var versionToken))
                {
                    context.Fail("Token con formato de identidad inválido.");
                    return;
                }

                var repo = context.HttpContext.RequestServices.GetRequiredService<IUsuarioRepository>();
                var usuario = await repo.ObtenerPorIdConDatos(usuarioId, context.HttpContext.RequestAborted);

                if (usuario is null || !usuario.Activo || !usuario.Personal.Activo || usuario.InhabilitadoPorFaltas || usuario.VersionToken != versionToken)
                {
                    context.Fail("La sesión fue invalidada o el usuario se encuentra inactivo.");
                    return;
                }

                var permisos = usuario.Roles
                    .Where(ur => ur.Activo && ur.Rol.Activo)
                    .SelectMany(ur => ur.Rol.PermisosRoles)
                    .Where(rp => rp.Activo && rp.Permiso.Activo)
                    .Select(rp => new Claim("permiso", rp.Permiso.Codigo));

                context.Principal!.AddIdentity(new ClaimsIdentity(permisos));
            }
        };
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("personales.gestionar", p => p.RequireClaim("permiso", "personales.gestionar"));
    options.AddPolicy("usuarios.gestionar", p => p.RequireClaim("permiso", "usuarios.gestionar"));
    options.AddPolicy("roles.gestionar", p => p.RequireClaim("permiso", "roles.gestionar"));
    options.AddPolicy("permisos.gestionar", p => p.RequireClaim("permiso", "permisos.gestionar"));
});

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

await InicializadorAutenticacion.InicializarAsync(app.Services, app.Configuration);

app.UseExceptionHandler();
app.UseAuthentication();
app.UseAuthorization();

app.MapLoginEndpoints();
app.MapPersonalesEndpoints();
app.MapUsuariosEndpoints();
app.MapRolesEndpoints();
app.MapPermisosEndpoints();

app.Run();

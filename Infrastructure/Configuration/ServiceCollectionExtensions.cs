using Application.Abstractions;
using Infrastructure.Persistence.Context;
using Infrastructure.Persistence.Repositories;
using Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Configuration;

public static class ServiceCollectionExtensions
{
    private const string NombreCadenaConexion = "MariaDB";
    private const string ClaveVersionServidor = "Database:ServerVersion";

    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString(NombreCadenaConexion);
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException($"Falta o está vacía la cadena de conexión '{NombreCadenaConexion}'.");

        var textoVersion = configuration[ClaveVersionServidor];
        if (string.IsNullOrWhiteSpace(textoVersion))
            throw new InvalidOperationException($"Falta o está vacía la configuración '{ClaveVersionServidor}'.");

        if (!ServerVersion.TryParse(textoVersion, out var serverVersion))
            throw new InvalidOperationException($"Valor inválido en '{ClaveVersionServidor}': '{textoVersion}'. Formato esperado: '11.4.10-mariadb'.");

        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseMySql(connectionString, serverVersion)
                   .UseSnakeCaseNamingConvention());

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IPersonalRepository, PersonalRepository>();
        services.AddScoped<IUsuarioRepository, UsuarioRepository>();
        services.AddScoped<IRolRepository, RolRepository>();
        services.AddScoped<IPermisoRepository, PermisoRepository>();
        services.AddScoped<IUsuarioRolRepository, UsuarioRolRepository>();
        services.AddScoped<IRolPermisoRepository, RolPermisoRepository>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
        services.AddScoped<ITokenRecuperacionRepository, TokenRecuperacionRepository>();
        services.AddScoped<IAvisoRepository, AvisoRepository>();
        services.AddScoped<ILecturaAvisoRepository, LecturaAvisoRepository>();

        services.AddScoped<IGeneradorTokens, GeneradorTokens>();
        services.AddScoped<IClaveHasher, ClaveHasher>();

        return services;
    }
}

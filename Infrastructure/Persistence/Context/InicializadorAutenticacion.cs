using Domain.Entities;
using Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Persistence.Context;

public static class InicializadorAutenticacion
{
    public static async Task InicializarAsync(IServiceProvider services, IConfiguration configuration, CancellationToken ct = default)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var rolAdmin = await AsegurarRolAsync(context, "ADMINISTRADOR", "Administrador del sistema", ct);
        await AsegurarRolAsync(context, "PREPARADOR", "Usuario estándar del sistema", ct);

        var codigosPermisos = new[]
        {
            ("Gestionar personales", "personales.gestionar"),
            ("Gestionar usuarios", "usuarios.gestionar"),
            ("Gestionar roles", "roles.gestionar"),
            ("Gestionar permisos", "permisos.gestionar")
        };

        foreach (var (etiqueta, codigo) in codigosPermisos)
        {
            var permiso = await context.Permisos.FirstOrDefaultAsync(p => p.Codigo == codigo, ct);
            if (permiso is null)
            {
                permiso = Permiso.Crear(etiqueta, codigo, null);
                context.Permisos.Add(permiso);
                await context.SaveChangesAsync(ct);
            }

            var existeVinculo = await context.RolesPermisos
                .AnyAsync(rp => rp.RolId == rolAdmin.Id && rp.PermisoId == permiso.Id, ct);

            if (!existeVinculo)
            {
                context.RolesPermisos.Add(RolPermiso.Crear(rolAdmin.Id, permiso.Id));
                await context.SaveChangesAsync(ct);
            }
        }

        var cedulaAdmin = configuration["AdminInicial:Cedula"];
        var correoAdmin = configuration["AdminInicial:Correo"];
        var claveAdmin = configuration["AdminInicial:Clave"];
        if (string.IsNullOrWhiteSpace(cedulaAdmin)
            || string.IsNullOrWhiteSpace(correoAdmin)
            || string.IsNullOrWhiteSpace(claveAdmin))
            return;

        var correoNormalizado = correoAdmin.Trim().ToLowerInvariant();
        var existeAdmin = await context.Personales.AnyAsync(p => p.Correo == correoNormalizado, ct);
        if (existeAdmin)
            return;

        var nombresAdmin = configuration["AdminInicial:Nombres"] ?? "Administrador";
        var apellidosAdmin = configuration["AdminInicial:Apellidos"] ?? "Principal";
        var hash = new ClaveHasher().Hash(claveAdmin);

        var personal = Personal.Crear(cedulaAdmin, nombresAdmin, apellidosAdmin, correoNormalizado, null, null);
        var usuario = Usuario.Crear(personal.Id, hash);
        usuario.AsignarRol(UsuarioRol.Crear(usuario.Id, rolAdmin.Id));
        personal.AgregarUsuario(usuario);

        context.Personales.Add(personal);
        await context.SaveChangesAsync(ct);
    }

    private static async Task<Rol> AsegurarRolAsync(ApplicationDbContext context, string nombre, string descripcion, CancellationToken ct)
    {
        var rol = await context.Roles.FirstOrDefaultAsync(r => r.Nombre == nombre, ct);
        if (rol is not null)
            return rol;

        rol = Rol.Crear(nombre, descripcion);
        context.Roles.Add(rol);
        await context.SaveChangesAsync(ct);
        return rol;
    }
}

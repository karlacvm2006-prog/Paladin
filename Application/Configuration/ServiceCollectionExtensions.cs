using Application.Features.Login.CerrarSesion;
using Application.Features.Login.IniciarSesion;
using Application.Features.Login.RefrescarToken;
using Application.Features.Login.RegistrarUsuario;
using Application.Features.Login.RestablecerContraseña;
using Application.Features.Login.SolicitarRecuperacionContraseña;
using Application.Features.Permisos.ActivarPermiso;
using Application.Features.Permisos.ActualizarPermiso;
using Application.Features.Permisos.CrearPermiso;
using Application.Features.Permisos.DesactivarPermiso;
using Application.Features.Permisos.ObtenerPermisoPorId;
using Application.Features.Permisos.ObtenerPermisos;
using Application.Features.Personales.ActivarPersonal;
using Application.Features.Personales.ActualizarPersonal;
using Application.Features.Personales.CrearPersonal;
using Application.Features.Personales.DesactivarPersonal;
using Application.Features.Personales.EliminarPersonal;
using Application.Features.Personales.ObtenerPersonales;
using Application.Features.Personales.ObtenerPersonalPorId;
using Application.Features.Roles.ActivarRol;
using Application.Features.Roles.ActualizarRol;
using Application.Features.Roles.AsignarPermisoRol;
using Application.Features.Roles.CrearRol;
using Application.Features.Roles.DesactivarPermisoRol;
using Application.Features.Roles.DesactivarRol;
using Application.Features.Roles.ObtenerPermisosRol;
using Application.Features.Roles.ObtenerRoles;
using Application.Features.Roles.ObtenerRolPorId;
using Application.Features.Usuarios.ActivarUsuario;
using Application.Features.Usuarios.AsignarRolUsuario;
using Application.Features.Usuarios.CambiarClaveUsuario;
using Application.Features.Usuarios.CrearUsuario;
using Application.Features.Usuarios.DesactivarRolUsuario;
using Application.Features.Usuarios.DesactivarUsuario;
using Application.Features.Usuarios.InvalidarSesionesUsuario;
using Application.Features.Usuarios.ObtenerRolesUsuario;
using Application.Features.Usuarios.ObtenerUsuarioPorId;
using Application.Features.Usuarios.ObtenerUsuarios;
using Application.Features.Usuarios.RehabilitarUsuario;
using Microsoft.Extensions.DependencyInjection;

namespace Application.Configuration;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<RegistrarUsuarioUseCase>();
        services.AddScoped<IniciarSesionUseCase>();
        services.AddScoped<RefrescarTokenUseCase>();
        services.AddScoped<CerrarSesionUseCase>();
        services.AddScoped<SolicitarRecuperacionContraseñaUseCase>();
        services.AddScoped<RestablecerContraseñaUseCase>();

        services.AddScoped<CrearPersonalUseCase>();
        services.AddScoped<ObtenerPersonalesUseCase>();
        services.AddScoped<ObtenerPersonalPorIdUseCase>();
        services.AddScoped<ActualizarPersonalUseCase>();
        services.AddScoped<ActivarPersonalUseCase>();
        services.AddScoped<DesactivarPersonalUseCase>();
        services.AddScoped<EliminarPersonalUseCase>();

        services.AddScoped<CrearRolUseCase>();
        services.AddScoped<ObtenerRolesUseCase>();
        services.AddScoped<ObtenerRolPorIdUseCase>();
        services.AddScoped<ActualizarRolUseCase>();
        services.AddScoped<ActivarRolUseCase>();
        services.AddScoped<DesactivarRolUseCase>();
        services.AddScoped<AsignarPermisoRolUseCase>();
        services.AddScoped<DesactivarPermisoRolUseCase>();
        services.AddScoped<ObtenerPermisosRolUseCase>();

        services.AddScoped<CrearPermisoUseCase>();
        services.AddScoped<ObtenerPermisosUseCase>();
        services.AddScoped<ObtenerPermisoPorIdUseCase>();
        services.AddScoped<ActualizarPermisoUseCase>();
        services.AddScoped<ActivarPermisoUseCase>();
        services.AddScoped<DesactivarPermisoUseCase>();

        services.AddScoped<CrearUsuarioUseCase>();
        services.AddScoped<ObtenerUsuariosUseCase>();
        services.AddScoped<ObtenerUsuarioPorIdUseCase>();
        services.AddScoped<CambiarClaveUsuarioUseCase>();
        services.AddScoped<ActivarUsuarioUseCase>();
        services.AddScoped<DesactivarUsuarioUseCase>();
        services.AddScoped<RehabilitarUsuarioUseCase>();
        services.AddScoped<InvalidarSesionesUsuarioUseCase>();
        services.AddScoped<AsignarRolUsuarioUseCase>();
        services.AddScoped<DesactivarRolUsuarioUseCase>();
        services.AddScoped<ObtenerRolesUsuarioUseCase>();

        return services;
    }
}

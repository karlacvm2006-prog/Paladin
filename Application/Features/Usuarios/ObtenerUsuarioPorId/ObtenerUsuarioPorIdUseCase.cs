using Application.Abstractions;
using Application.Exceptions;

namespace Application.Features.Usuarios.ObtenerUsuarioPorId;

public class ObtenerUsuarioPorIdUseCase
{
    private readonly IUsuarioRepository _usuarioRepository;

    public ObtenerUsuarioPorIdUseCase(IUsuarioRepository usuarioRepository)
    {
        _usuarioRepository = usuarioRepository;
    }

    public async Task<ObtenerUsuarioPorIdResponse> Ejecutar(Guid id, CancellationToken ct = default)
    {
        var u = await _usuarioRepository.ObtenerPorIdConDatos(id, ct)
            ?? throw new UsuarioNoEncontradoException(id);

        var rolesActivos = u.Roles
            .Where(ur => ur.Activo && ur.Rol.Activo)
            .Select(ur => ur.Rol)
            .ToList();

        var roles = rolesActivos.Select(r => r.Nombre).Distinct().ToList();
        var permisos = rolesActivos
            .SelectMany(r => r.PermisosRoles)
            .Where(rp => rp.Activo && rp.Permiso.Activo)
            .Select(rp => rp.Permiso.Codigo)
            .Distinct()
            .ToList();

        return new ObtenerUsuarioPorIdResponse(
            u.Id,
            u.PersonalId,
            u.Personal.Cedula,
            $"{u.Personal.Nombres} {u.Personal.Apellidos}".Trim(),
            u.Personal.Correo,
            u.VersionToken,
            u.IntentosFallidos,
            u.BloqueadoHasta,
            u.InhabilitadoPorFaltas,
            u.Activo,
            u.UltimoAcceso,
            roles,
            permisos);
    }
}

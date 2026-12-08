using Application.Abstractions;
using Application.Exceptions;

namespace Application.Features.Usuarios.ObtenerRolesUsuario;

public class ObtenerRolesUsuarioUseCase
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IUsuarioRolRepository _usuarioRolRepository;

    public ObtenerRolesUsuarioUseCase(IUsuarioRepository usuarioRepository, IUsuarioRolRepository usuarioRolRepository)
    {
        _usuarioRepository = usuarioRepository;
        _usuarioRolRepository = usuarioRolRepository;
    }

    public async Task<List<ObtenerRolesUsuarioResponse>> Ejecutar(Guid usuarioId, CancellationToken ct = default)
    {
        _ = await _usuarioRepository.ObtenerPorId(usuarioId, ct)
            ?? throw new UsuarioNoEncontradoException(usuarioId);

        var roles = await _usuarioRolRepository.ObtenerPorUsuarioId(usuarioId, ct);

        return roles.Select(ur => new ObtenerRolesUsuarioResponse(ur.RolId, ur.Rol.Nombre, ur.Activo)).ToList();
    }
}

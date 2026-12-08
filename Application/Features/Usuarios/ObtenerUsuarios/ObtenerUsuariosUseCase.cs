using Application.Abstractions;

namespace Application.Features.Usuarios.ObtenerUsuarios;

public class ObtenerUsuariosUseCase
{
    private readonly IUsuarioRepository _usuarioRepository;

    public ObtenerUsuariosUseCase(IUsuarioRepository usuarioRepository)
    {
        _usuarioRepository = usuarioRepository;
    }

    public async Task<List<ObtenerUsuariosResponse>> Ejecutar(CancellationToken ct = default)
    {
        var usuarios = await _usuarioRepository.ObtenerTodosConDatos(ct);

        return usuarios.Select(u => new ObtenerUsuariosResponse(
            u.Id,
            u.PersonalId,
            u.Personal.Cedula,
            $"{u.Personal.Nombres} {u.Personal.Apellidos}".Trim(),
            u.Personal.Correo,
            u.Activo,
            u.InhabilitadoPorFaltas,
            u.UltimoAcceso,
            u.Roles.Where(ur => ur.Activo && ur.Rol.Activo).Select(ur => ur.Rol.Nombre).ToList())).ToList();
    }
}

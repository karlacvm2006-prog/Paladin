using Application.Abstractions;
using Application.Exceptions;

namespace Application.Features.Roles.ObtenerPermisosRol;

public class ObtenerPermisosRolUseCase
{
    private readonly IRolRepository _rolRepository;
    private readonly IRolPermisoRepository _rolPermisoRepository;

    public ObtenerPermisosRolUseCase(IRolRepository rolRepository, IRolPermisoRepository rolPermisoRepository)
    {
        _rolRepository = rolRepository;
        _rolPermisoRepository = rolPermisoRepository;
    }

    public async Task<List<ObtenerPermisosRolResponse>> Ejecutar(Guid rolId, CancellationToken ct = default)
    {
        _ = await _rolRepository.ObtenerPorId(rolId, ct)
            ?? throw new RolNoEncontradoException(rolId);

        var asignaciones = await _rolPermisoRepository.ObtenerPorRolId(rolId, ct);

        return asignaciones.Select(rp => new ObtenerPermisosRolResponse(
            rp.PermisoId,
            rp.Permiso.Etiqueta,
            rp.Permiso.Codigo,
            rp.Activo)).ToList();
    }
}

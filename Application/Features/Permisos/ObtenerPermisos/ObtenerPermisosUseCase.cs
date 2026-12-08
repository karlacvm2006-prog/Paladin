using Application.Abstractions;

namespace Application.Features.Permisos.ObtenerPermisos;

public class ObtenerPermisosUseCase
{
    private readonly IPermisoRepository _permisoRepository;

    public ObtenerPermisosUseCase(IPermisoRepository permisoRepository)
    {
        _permisoRepository = permisoRepository;
    }

    public async Task<List<ObtenerPermisosResponse>> Ejecutar(CancellationToken ct = default)
    {
        var permisos = await _permisoRepository.ObtenerTodos(ct);

        return permisos.Select(p => new ObtenerPermisosResponse(
            p.Id,
            p.Etiqueta,
            p.Codigo,
            p.Descripcion,
            p.Activo,
            p.FechaCreacion,
            p.FechaActualizacion)).ToList();
    }
}

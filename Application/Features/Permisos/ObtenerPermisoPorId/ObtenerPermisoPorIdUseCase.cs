using Application.Abstractions;
using Application.Exceptions;

namespace Application.Features.Permisos.ObtenerPermisoPorId;

public class ObtenerPermisoPorIdUseCase
{
    private readonly IPermisoRepository _permisoRepository;

    public ObtenerPermisoPorIdUseCase(IPermisoRepository permisoRepository)
    {
        _permisoRepository = permisoRepository;
    }

    public async Task<ObtenerPermisoPorIdResponse> Ejecutar(Guid id, CancellationToken ct = default)
    {
        var permiso = await _permisoRepository.ObtenerPorId(id, ct)
            ?? throw new PermisoNoEncontradoException(id);

        return new ObtenerPermisoPorIdResponse(
            permiso.Id,
            permiso.Etiqueta,
            permiso.Codigo,
            permiso.Descripcion,
            permiso.Activo,
            permiso.FechaCreacion,
            permiso.FechaActualizacion);
    }
}

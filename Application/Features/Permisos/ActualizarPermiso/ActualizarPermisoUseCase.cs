using Application.Abstractions;
using Application.Exceptions;

namespace Application.Features.Permisos.ActualizarPermiso;

public class ActualizarPermisoUseCase
{
    private readonly IPermisoRepository _permisoRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ActualizarPermisoUseCase(IPermisoRepository permisoRepository, IUnitOfWork unitOfWork)
    {
        _permisoRepository = permisoRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ActualizarPermisoResponse> Ejecutar(Guid id, ActualizarPermisoRequest request, CancellationToken ct = default)
    {
        var permiso = await _permisoRepository.ObtenerPorId(id, ct)
            ?? throw new PermisoNoEncontradoException(id);

        permiso.Actualizar(request.Etiqueta, request.Codigo, request.Descripcion);
        _permisoRepository.Actualizar(permiso);
        await _unitOfWork.SaveChangesAsync(ct);

        return new ActualizarPermisoResponse(
            permiso.Id,
            permiso.Etiqueta,
            permiso.Codigo,
            permiso.Descripcion,
            permiso.Activo,
            permiso.FechaCreacion,
            permiso.FechaActualizacion);
    }
}

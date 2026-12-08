using Application.Abstractions;
using Application.Exceptions;

namespace Application.Features.Permisos.ActivarPermiso;

public class ActivarPermisoUseCase
{
    private readonly IPermisoRepository _permisoRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ActivarPermisoUseCase(IPermisoRepository permisoRepository, IUnitOfWork unitOfWork)
    {
        _permisoRepository = permisoRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Ejecutar(Guid id, CancellationToken ct = default)
    {
        var permiso = await _permisoRepository.ObtenerPorId(id, ct)
            ?? throw new PermisoNoEncontradoException(id);

        permiso.Activar();
        _permisoRepository.Actualizar(permiso);
        await _unitOfWork.SaveChangesAsync(ct);
    }
}

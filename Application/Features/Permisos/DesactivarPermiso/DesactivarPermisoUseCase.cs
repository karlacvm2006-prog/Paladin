using Application.Abstractions;
using Application.Exceptions;

namespace Application.Features.Permisos.DesactivarPermiso;

public class DesactivarPermisoUseCase
{
    private readonly IPermisoRepository _permisoRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DesactivarPermisoUseCase(IPermisoRepository permisoRepository, IUnitOfWork unitOfWork)
    {
        _permisoRepository = permisoRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Ejecutar(Guid id, CancellationToken ct = default)
    {
        var permiso = await _permisoRepository.ObtenerPorId(id, ct)
            ?? throw new PermisoNoEncontradoException(id);

        if (permiso.Codigo == "permisos.gestionar")
            throw new ConflictoException("Este permiso no se puede desactivar.");

        permiso.Desactivar();
        _permisoRepository.Actualizar(permiso);
        await _unitOfWork.SaveChangesAsync(ct);
    }
}

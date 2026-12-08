using Application.Abstractions;
using Domain.Entities;

namespace Application.Features.Permisos.CrearPermiso;

public class CrearPermisoUseCase
{
    private readonly IPermisoRepository _permisoRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CrearPermisoUseCase(IPermisoRepository permisoRepository, IUnitOfWork unitOfWork)
    {
        _permisoRepository = permisoRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<CrearPermisoResponse> Ejecutar(CrearPermisoRequest request, CancellationToken ct = default)
    {
        var permiso = Permiso.Crear(request.Etiqueta, request.Codigo, request.Descripcion);
        _permisoRepository.Agregar(permiso);
        await _unitOfWork.SaveChangesAsync(ct);

        return new CrearPermisoResponse(permiso.Id, permiso.Etiqueta, permiso.Codigo, permiso.Descripcion, permiso.Activo, permiso.FechaCreacion);
    }
}

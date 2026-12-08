using Application.Abstractions;
using Domain.Entities;

namespace Application.Features.Roles.CrearRol;

public class CrearRolUseCase
{
    private readonly IRolRepository _rolRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CrearRolUseCase(IRolRepository rolRepository, IUnitOfWork unitOfWork)
    {
        _rolRepository = rolRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<CrearRolResponse> Ejecutar(CrearRolRequest request, CancellationToken ct = default)
    {
        var rol = Rol.Crear(request.Nombre, request.Descripcion);
        _rolRepository.Agregar(rol);
        await _unitOfWork.SaveChangesAsync(ct);

        return new CrearRolResponse(rol.Id, rol.Nombre, rol.Descripcion, rol.Activo, rol.FechaCreacion);
    }
}

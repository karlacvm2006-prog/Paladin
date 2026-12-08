using Application.Abstractions;
using Application.Exceptions;

namespace Application.Features.Roles.ActualizarRol;

public class ActualizarRolUseCase
{
    private readonly IRolRepository _rolRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ActualizarRolUseCase(IRolRepository rolRepository, IUnitOfWork unitOfWork)
    {
        _rolRepository = rolRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ActualizarRolResponse> Ejecutar(Guid id, ActualizarRolRequest request, CancellationToken ct = default)
    {
        var rol = await _rolRepository.ObtenerPorId(id, ct)
            ?? throw new RolNoEncontradoException(id);

        rol.Actualizar(request.Nombre, request.Descripcion);
        _rolRepository.Actualizar(rol);
        await _unitOfWork.SaveChangesAsync(ct);

        return new ActualizarRolResponse(rol.Id, rol.Nombre, rol.Descripcion, rol.Activo, rol.FechaCreacion, rol.FechaActualizacion);
    }
}

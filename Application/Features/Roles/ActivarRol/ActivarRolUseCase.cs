using Application.Abstractions;
using Application.Exceptions;

namespace Application.Features.Roles.ActivarRol;

public class ActivarRolUseCase
{
    private readonly IRolRepository _rolRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ActivarRolUseCase(IRolRepository rolRepository, IUnitOfWork unitOfWork)
    {
        _rolRepository = rolRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Ejecutar(Guid id, CancellationToken ct = default)
    {
        var rol = await _rolRepository.ObtenerPorId(id, ct)
            ?? throw new RolNoEncontradoException(id);

        rol.Activar();
        _rolRepository.Actualizar(rol);
        await _unitOfWork.SaveChangesAsync(ct);
    }
}

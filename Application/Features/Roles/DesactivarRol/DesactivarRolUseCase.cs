using Application.Abstractions;
using Application.Exceptions;

namespace Application.Features.Roles.DesactivarRol;

public class DesactivarRolUseCase
{
    private readonly IRolRepository _rolRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DesactivarRolUseCase(IRolRepository rolRepository, IUnitOfWork unitOfWork)
    {
        _rolRepository = rolRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Ejecutar(Guid id, CancellationToken ct = default)
    {
        var rol = await _rolRepository.ObtenerPorId(id, ct)
            ?? throw new RolNoEncontradoException(id);

        rol.Desactivar();
        _rolRepository.Actualizar(rol);
        await _unitOfWork.SaveChangesAsync(ct);
    }
}

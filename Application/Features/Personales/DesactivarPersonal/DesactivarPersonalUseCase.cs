using Application.Abstractions;
using Application.Exceptions;

namespace Application.Features.Personales.DesactivarPersonal;

public class DesactivarPersonalUseCase
{
    private readonly IPersonalRepository _personalRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DesactivarPersonalUseCase(IPersonalRepository personalRepository, IUnitOfWork unitOfWork)
    {
        _personalRepository = personalRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Ejecutar(Guid id, CancellationToken ct = default)
    {
        var personal = await _personalRepository.ObtenerPorId(id, ct)
            ?? throw new PersonalNoEncontradoException(id);

        personal.Desactivar();
        _personalRepository.Actualizar(personal);
        await _unitOfWork.SaveChangesAsync(ct);
    }
}

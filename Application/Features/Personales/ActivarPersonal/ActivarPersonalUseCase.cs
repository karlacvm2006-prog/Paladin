using Application.Abstractions;
using Application.Exceptions;

namespace Application.Features.Personales.ActivarPersonal;

public class ActivarPersonalUseCase
{
    private readonly IPersonalRepository _personalRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ActivarPersonalUseCase(IPersonalRepository personalRepository, IUnitOfWork unitOfWork)
    {
        _personalRepository = personalRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Ejecutar(Guid id, CancellationToken ct = default)
    {
        var personal = await _personalRepository.ObtenerPorId(id, ct)
            ?? throw new PersonalNoEncontradoException(id);

        personal.Activar();
        _personalRepository.Actualizar(personal);
        await _unitOfWork.SaveChangesAsync(ct);
    }
}

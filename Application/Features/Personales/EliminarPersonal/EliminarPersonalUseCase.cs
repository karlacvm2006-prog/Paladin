using Application.Abstractions;
using Application.Exceptions;

namespace Application.Features.Personales.EliminarPersonal;

public class EliminarPersonalUseCase
{
    private readonly IPersonalRepository _personalRepository;
    private readonly IUnitOfWork _unitOfWork;

    public EliminarPersonalUseCase(IPersonalRepository personalRepository, IUnitOfWork unitOfWork)
    {
        _personalRepository = personalRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Ejecutar(Guid id, CancellationToken ct = default)
    {
        var personal = await _personalRepository.ObtenerPorId(id, ct)
            ?? throw new PersonalNoEncontradoException(id);

        _personalRepository.Eliminar(personal);
        await _unitOfWork.SaveChangesAsync(ct);
    }
}

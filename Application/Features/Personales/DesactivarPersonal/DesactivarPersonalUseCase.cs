using Application.Abstractions;
using Application.Exceptions;

namespace Application.Features.Personales.DesactivarPersonal;

public class DesactivarPersonalUseCase
{
    private readonly IPersonalRepository _personalRepository;
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DesactivarPersonalUseCase(IPersonalRepository personalRepository, IUsuarioRepository usuarioRepository, IUnitOfWork unitOfWork)
    {
        _personalRepository = personalRepository;
        _usuarioRepository = usuarioRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Ejecutar(Guid id, CancellationToken ct = default)
    {
        var personal = await _personalRepository.ObtenerPorId(id, ct)
            ?? throw new PersonalNoEncontradoException(id);

        if (!await _usuarioRepository.HayOtroAdministrador(personal.Id, ct))
            throw new ConflictoException("Es el único administrador activo. Asigna otro antes de continuar.");

        personal.Desactivar();
        _personalRepository.Actualizar(personal);
        await _unitOfWork.SaveChangesAsync(ct);
    }
}

using Application.Abstractions;
using Application.Exceptions;

namespace Application.Features.Usuarios.ActivarUsuario;

public class ActivarUsuarioUseCase
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ActivarUsuarioUseCase(IUsuarioRepository usuarioRepository, IUnitOfWork unitOfWork)
    {
        _usuarioRepository = usuarioRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Ejecutar(Guid id, CancellationToken ct = default)
    {
        var usuario = await _usuarioRepository.ObtenerPorId(id, ct)
            ?? throw new UsuarioNoEncontradoException(id);

        usuario.Activar();
        _usuarioRepository.Actualizar(usuario);
        await _unitOfWork.SaveChangesAsync(ct);
    }
}

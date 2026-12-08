using Application.Abstractions;
using Application.Exceptions;

namespace Application.Features.Usuarios.RehabilitarUsuario;

public class RehabilitarUsuarioUseCase
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IUnitOfWork _unitOfWork;

    public RehabilitarUsuarioUseCase(IUsuarioRepository usuarioRepository, IUnitOfWork unitOfWork)
    {
        _usuarioRepository = usuarioRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Ejecutar(Guid id, CancellationToken ct = default)
    {
        var usuario = await _usuarioRepository.ObtenerPorId(id, ct)
            ?? throw new UsuarioNoEncontradoException(id);

        usuario.RehabilitarCuenta();
        _usuarioRepository.Actualizar(usuario);
        await _unitOfWork.SaveChangesAsync(ct);
    }
}

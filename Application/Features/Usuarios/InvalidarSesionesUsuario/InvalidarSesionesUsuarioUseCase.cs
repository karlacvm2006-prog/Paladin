using Application.Abstractions;
using Application.Exceptions;

namespace Application.Features.Usuarios.InvalidarSesionesUsuario;

public class InvalidarSesionesUsuarioUseCase
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IUnitOfWork _unitOfWork;

    public InvalidarSesionesUsuarioUseCase(
        IUsuarioRepository usuarioRepository,
        IRefreshTokenRepository refreshTokenRepository,
        IUnitOfWork unitOfWork)
    {
        _usuarioRepository = usuarioRepository;
        _refreshTokenRepository = refreshTokenRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Ejecutar(Guid id, CancellationToken ct = default)
    {
        var usuario = await _usuarioRepository.ObtenerPorId(id, ct)
            ?? throw new UsuarioNoEncontradoException(id);

        usuario.InvalidarSesiones();
        _usuarioRepository.Actualizar(usuario);
        await _refreshTokenRepository.RevocarTokensActivosDeUsuario(usuario.Id, DateTime.UtcNow, ct);
        await _unitOfWork.SaveChangesAsync(ct);
    }
}

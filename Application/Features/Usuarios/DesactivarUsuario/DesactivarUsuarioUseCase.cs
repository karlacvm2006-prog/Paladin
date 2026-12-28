using Application.Abstractions;
using Application.Exceptions;

namespace Application.Features.Usuarios.DesactivarUsuario;

public class DesactivarUsuarioUseCase
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DesactivarUsuarioUseCase(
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

        if (!await _usuarioRepository.HayOtroAdministrador(usuario.PersonalId, ct))
            throw new ConflictoException("Es el único administrador activo. Asigna otro antes de continuar.");

        usuario.Desactivar();
        _usuarioRepository.Actualizar(usuario);
        await _refreshTokenRepository.RevocarTokensActivosDeUsuario(usuario.Id, DateTime.UtcNow, ct);
        await _unitOfWork.SaveChangesAsync(ct);
    }
}

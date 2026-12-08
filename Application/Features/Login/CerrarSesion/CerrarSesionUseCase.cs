using Application.Abstractions;
using Application.Exceptions;
using Domain.Exceptions;

namespace Application.Features.Login.CerrarSesion;

public class CerrarSesionUseCase
{
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IGeneradorTokens _generadorTokens;
    private readonly IUsuarioActual _usuarioActual;
    private readonly IUnitOfWork _unitOfWork;

    public CerrarSesionUseCase(
        IRefreshTokenRepository refreshTokenRepository,
        IUsuarioRepository usuarioRepository,
        IGeneradorTokens generadorTokens,
        IUsuarioActual usuarioActual,
        IUnitOfWork unitOfWork)
    {
        _refreshTokenRepository = refreshTokenRepository;
        _usuarioRepository = usuarioRepository;
        _generadorTokens = generadorTokens;
        _usuarioActual = usuarioActual;
        _unitOfWork = unitOfWork;
    }

    public async Task<CerrarSesionResponse> Ejecutar(CerrarSesionRequest request, CancellationToken ct = default)
    {
        var usuarioId = _usuarioActual.UsuarioId
            ?? throw new TokenInvalidoException("No se pudo identificar al usuario autenticado.");

        if (string.IsNullOrWhiteSpace(request.RefreshToken))
            throw new DomainException("El refresh token es obligatorio.");

        var usuario = await _usuarioRepository.ObtenerPorId(usuarioId, ct)
            ?? throw new UsuarioNoEncontradoException(usuarioId);

        var hash = _generadorTokens.HashearToken(request.RefreshToken);
        var token = await _refreshTokenRepository.ObtenerPorHash(hash, ct);

        if (token is null
            || token.UsuarioId != usuarioId
            || token.RevocadoEn.HasValue
            || token.ReemplazadoPorHash is not null)
            throw new TokenInvalidoException();

        token.Revocar(DateTime.UtcNow);
        _refreshTokenRepository.Actualizar(token);

        usuario.InvalidarSesiones();
        _usuarioRepository.Actualizar(usuario);
        await _unitOfWork.SaveChangesAsync(ct);

        return new CerrarSesionResponse("Sesión cerrada correctamente.");
    }
}

using Application.Abstractions;
using Application.Exceptions;
using Domain.Exceptions;

namespace Application.Features.Login.RestablecerContraseña;

public class RestablecerContraseñaUseCase
{
    private readonly ITokenRecuperacionRepository _tokenRecuperacionRepository;
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IClaveHasher _claveHasher;
    private readonly IGeneradorTokens _generadorTokens;
    private readonly IUnitOfWork _unitOfWork;

    public RestablecerContraseñaUseCase(
        ITokenRecuperacionRepository tokenRecuperacionRepository,
        IUsuarioRepository usuarioRepository,
        IRefreshTokenRepository refreshTokenRepository,
        IClaveHasher claveHasher,
        IGeneradorTokens generadorTokens,
        IUnitOfWork unitOfWork)
    {
        _tokenRecuperacionRepository = tokenRecuperacionRepository;
        _usuarioRepository = usuarioRepository;
        _refreshTokenRepository = refreshTokenRepository;
        _claveHasher = claveHasher;
        _generadorTokens = generadorTokens;
        _unitOfWork = unitOfWork;
    }

    public async Task<RestablecerContraseñaResponse> Ejecutar(
        RestablecerContraseñaRequest request,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Token))
            throw new DomainException("El token de recuperación es obligatorio.");

        if (string.IsNullOrWhiteSpace(request.NuevaContraseña) || request.NuevaContraseña.Length < 6)
            throw new DomainException("La nueva contraseña debe tener al menos 6 caracteres.");

        var ahora = DateTime.UtcNow;
        var tokenHash = _generadorTokens.HashearToken(request.Token);

        var tokenEntidad = await _tokenRecuperacionRepository.ObtenerPorHash(tokenHash, ct)
            ?? throw new TokenInvalidoException();

        if (!tokenEntidad.EsValido(ahora))
            throw new TokenInvalidoException();

        var usuario = await _usuarioRepository.ObtenerPorIdConDatos(tokenEntidad.UsuarioId, ct)
            ?? throw new UsuarioNoEncontradoException(tokenEntidad.UsuarioId);

        if (!usuario.Activo || !usuario.Personal.Activo || usuario.InhabilitadoPorFaltas)
            throw new CuentaInhabilitadaException("La cuenta no se encuentra habilitada para restablecer la contraseña.");

        var nuevaClaveHash = _claveHasher.Hash(request.NuevaContraseña);
        usuario.CambiarClave(nuevaClaveHash);
        tokenEntidad.MarcarUsado(ahora);

        _usuarioRepository.Actualizar(usuario);
        _tokenRecuperacionRepository.Actualizar(tokenEntidad);
        await _refreshTokenRepository.RevocarTokensActivosDeUsuario(usuario.Id, ahora, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return new RestablecerContraseñaResponse("Contraseña restablecida correctamente.");
    }
}

using Application.Abstractions;
using Application.Exceptions;
using Domain.Exceptions;

namespace Application.Features.Usuarios.CambiarClaveUsuario;

public class CambiarClaveUsuarioUseCase
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IClaveHasher _claveHasher;
    private readonly IUnitOfWork _unitOfWork;

    public CambiarClaveUsuarioUseCase(
        IUsuarioRepository usuarioRepository,
        IRefreshTokenRepository refreshTokenRepository,
        IClaveHasher claveHasher,
        IUnitOfWork unitOfWork)
    {
        _usuarioRepository = usuarioRepository;
        _refreshTokenRepository = refreshTokenRepository;
        _claveHasher = claveHasher;
        _unitOfWork = unitOfWork;
    }

    public async Task Ejecutar(Guid id, CambiarClaveUsuarioRequest request, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.NuevaContraseña) || request.NuevaContraseña.Length < 6)
            throw new DomainException("La nueva contraseña debe tener al menos 6 caracteres.");

        var usuario = await _usuarioRepository.ObtenerPorId(id, ct)
            ?? throw new UsuarioNoEncontradoException(id);

        usuario.CambiarClave(_claveHasher.Hash(request.NuevaContraseña));
        _usuarioRepository.Actualizar(usuario);
        await _refreshTokenRepository.RevocarTokensActivosDeUsuario(usuario.Id, DateTime.UtcNow, ct);
        await _unitOfWork.SaveChangesAsync(ct);
    }
}

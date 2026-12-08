using Application.Abstractions;
using Application.Exceptions;
using Domain.Entities;
using Domain.Exceptions;

namespace Application.Features.Login.RefrescarToken;

public class RefrescarTokenUseCase
{
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IGeneradorTokens _generadorTokens;
    private readonly IUnitOfWork _unitOfWork;

    public RefrescarTokenUseCase(
        IRefreshTokenRepository refreshTokenRepository,
        IUsuarioRepository usuarioRepository,
        IGeneradorTokens generadorTokens,
        IUnitOfWork unitOfWork)
    {
        _refreshTokenRepository = refreshTokenRepository;
        _usuarioRepository = usuarioRepository;
        _generadorTokens = generadorTokens;
        _unitOfWork = unitOfWork;
    }

    public async Task<RefrescarTokenResponse> Ejecutar(RefrescarTokenRequest request, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.RefreshToken))
            throw new DomainException("El refresh token es obligatorio.");

        var ahora = DateTime.UtcNow;
        var hash = _generadorTokens.HashearToken(request.RefreshToken);

        var tokenActual = await _refreshTokenRepository.ObtenerPorHash(hash, ct)
            ?? throw new TokenInvalidoException();

        if (tokenActual.RevocadoEn.HasValue || tokenActual.ReemplazadoPorHash is not null)
        {
            await _refreshTokenRepository.RevocarTokensActivosDeUsuario(tokenActual.UsuarioId, ahora, ct);
            tokenActual.Usuario.InvalidarSesiones();
            _usuarioRepository.Actualizar(tokenActual.Usuario);
            await _unitOfWork.SaveChangesAsync(ct);
            throw new TokenInvalidoException("Se detectó reutilización de refresh token. Las sesiones han sido cerradas.");
        }

        if (tokenActual.ExpiraEn <= ahora)
            throw new TokenInvalidoException("El refresh token ha expirado.");

        var usuario = tokenActual.Usuario;
        if (!usuario.Activo || !usuario.Personal.Activo || usuario.InhabilitadoPorFaltas || usuario.EstaBloqueado(ahora))
            throw new CuentaInhabilitadaException("La cuenta no se encuentra habilitada para renovar sesión.");

        var rolesActivos = usuario.Roles
            .Where(ur => ur.Activo && ur.Rol.Activo)
            .Select(ur => ur.Rol)
            .ToList();

        var roles = rolesActivos
            .Select(r => r.Nombre)
            .Distinct()
            .ToList();

        var permisos = rolesActivos
            .SelectMany(r => r.PermisosRoles)
            .Where(rp => rp.Activo && rp.Permiso.Activo)
            .Select(rp => rp.Permiso.Codigo)
            .Distinct()
            .ToList();

        var (nuevoAccess, expiraAccess) = _generadorTokens.GenerarAccessToken(usuario, roles, permisos);
        var (nuevoPlano, nuevoHash, expiraRefresh) = _generadorTokens.GenerarRefreshToken();

        tokenActual.MarcarReemplazado(nuevoHash);
        _refreshTokenRepository.Actualizar(tokenActual);

        var nuevoRefresh = RefreshToken.Crear(usuario.Id, nuevoHash, expiraRefresh);
        _refreshTokenRepository.Agregar(nuevoRefresh);
        await _unitOfWork.SaveChangesAsync(ct);

        return new RefrescarTokenResponse(
            usuario.Id,
            nuevoAccess,
            expiraAccess,
            nuevoPlano,
            expiraRefresh
        );
    }
}

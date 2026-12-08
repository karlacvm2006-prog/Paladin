using Application.Abstractions;
using Application.Exceptions;
using Domain.Entities;
using Domain.Exceptions;

namespace Application.Features.Login.IniciarSesion;

public class IniciarSesionUseCase
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IClaveHasher _claveHasher;
    private readonly IGeneradorTokens _generadorTokens;
    private readonly IUnitOfWork _unitOfWork;

    public IniciarSesionUseCase(
        IUsuarioRepository usuarioRepository,
        IRefreshTokenRepository refreshTokenRepository,
        IClaveHasher claveHasher,
        IGeneradorTokens generadorTokens,
        IUnitOfWork unitOfWork)
    {
        _usuarioRepository = usuarioRepository;
        _refreshTokenRepository = refreshTokenRepository;
        _claveHasher = claveHasher;
        _generadorTokens = generadorTokens;
        _unitOfWork = unitOfWork;
    }

    public async Task<IniciarSesionResponse> Ejecutar(IniciarSesionRequest request, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Correo) || string.IsNullOrWhiteSpace(request.Contraseña))
            throw new DomainException("El correo y la contraseña son obligatorios.");

        var ahora = DateTime.UtcNow;

        var usuario = await _usuarioRepository.ObtenerPorCorreoConDatos(request.Correo, ct)
            ?? throw new CredencialesInvalidasException();

        if (!usuario.Activo)
            throw new CuentaInhabilitadaException("La cuenta de usuario se encuentra inactiva.");

        if (!usuario.Personal.Activo)
            throw new CuentaInhabilitadaException("El registro de personal se encuentra inactivo.");

        if (usuario.InhabilitadoPorFaltas)
            throw new CuentaInhabilitadaException("La cuenta se encuentra inhabilitada por acumulación de faltas.");

        if (usuario.EstaBloqueado(ahora))
            throw new CuentaInhabilitadaException("La cuenta está bloqueada temporalmente por intentos fallidos.");

        var claveValida = _claveHasher.Verificar(request.Contraseña, usuario.ClaveHash);
        if (!claveValida)
        {
            usuario.RegistrarIntentoFallido(ahora);
            _usuarioRepository.Actualizar(usuario);
            await _unitOfWork.SaveChangesAsync(ct);
            throw new CredencialesInvalidasException();
        }

        usuario.RegistrarAccesoExitoso(ahora);
        _usuarioRepository.Actualizar(usuario);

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

        var (accessToken, expiraAccess) = _generadorTokens.GenerarAccessToken(usuario, roles, permisos);
        var (refreshTokenPlano, refreshTokenHash, expiraRefresh) = _generadorTokens.GenerarRefreshToken();

        var refreshEntidad = RefreshToken.Crear(usuario.Id, refreshTokenHash, expiraRefresh);
        _refreshTokenRepository.Agregar(refreshEntidad);
        await _unitOfWork.SaveChangesAsync(ct);

        var nombreCompleto = $"{usuario.Personal.Nombres} {usuario.Personal.Apellidos}".Trim();

        return new IniciarSesionResponse(
            usuario.Id,
            usuario.Personal.Correo,
            nombreCompleto,
            roles,
            permisos,
            accessToken,
            expiraAccess,
            refreshTokenPlano,
            expiraRefresh
        );
    }
}

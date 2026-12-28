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
            throw new DomainException("El correo o la cédula y la contraseña son obligatorios.");

        var ahora = DateTime.UtcNow;

        var usuario = request.Correo.Contains('@')
            ? await _usuarioRepository.ObtenerPorCorreoConDatos(request.Correo, ct)
            : await _usuarioRepository.ObtenerPorCedulaConDatos(Personal.NormalizarCedula(request.Correo), ct);

        if (usuario is null)
            throw new CredencialesInvalidasException();

        if (usuario.EstaBloqueado(ahora))
            throw new CredencialesInvalidasException();

        if (!_claveHasher.Verificar(request.Contraseña, usuario.ClaveHash))
        {
            await RegistrarAcceso(usuario, false, ahora, ct);
            throw new CredencialesInvalidasException();
        }

        if (!usuario.Activo)
            throw new CuentaInhabilitadaException("La cuenta de usuario se encuentra inactiva.");

        if (!usuario.Personal.Activo)
            throw new CuentaInhabilitadaException("El registro de personal se encuentra inactivo.");

        if (usuario.InhabilitadoPorFaltas)
            throw new CuentaInhabilitadaException("La cuenta se encuentra inhabilitada por acumulación de faltas.");

        await RegistrarAcceso(usuario, true, ahora, ct);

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

        var (accessToken, expiraAccess) = _generadorTokens.GenerarAccessToken(usuario, roles);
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

    private async Task RegistrarAcceso(Usuario usuario, bool claveValida, DateTime ahora, CancellationToken ct)
    {
        while (!usuario.EstaBloqueado(ahora))
        {
            if (claveValida)
                usuario.RegistrarAccesoExitoso(ahora);
            else
                usuario.RegistrarIntentoFallido(ahora);

            try
            {
                await _unitOfWork.SaveChangesAsync(ct);
                return;
            }
            catch (ConflictoException)
            {
                await _usuarioRepository.Recargar(usuario, ct);
            }
        }

        throw new CredencialesInvalidasException();
    }
}

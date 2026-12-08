using Domain.Exceptions;

namespace Domain.Entities;

public sealed class Usuario
{
    public const int LongitudMaximaClaveHash = 256;
    public const int MaximoIntentosFallidos = 5;
    public const int MinutosBloqueo = 15;

    private readonly List<UsuarioRol> _roles = new();
    private readonly List<RefreshToken> _refreshTokens = new();
    private readonly List<TokenRecuperacion> _tokensRecuperacion = new();

    public Guid Id { get; private set; }
    public Guid PersonalId { get; private set; }
    public Personal Personal { get; private set; } = null!;
    public string ClaveHash { get; private set; } = string.Empty;
    public int VersionToken { get; private set; }
    public int IntentosFallidos { get; private set; }
    public DateTime? BloqueadoHasta { get; private set; }
    public DateTime? UltimoAcceso { get; private set; }
    public bool InhabilitadoPorFaltas { get; private set; }
    public bool Activo { get; private set; }
    public DateTime FechaCreacion { get; private set; }
    public DateTime? FechaActualizacion { get; private set; }

    public IReadOnlyCollection<UsuarioRol> Roles => _roles;
    public IReadOnlyCollection<RefreshToken> RefreshTokens => _refreshTokens;
    public IReadOnlyCollection<TokenRecuperacion> TokensRecuperacion => _tokensRecuperacion;

    private Usuario() { }

    public static Usuario Crear(Guid personalId, string claveHash)
    {
        Validar(personalId, claveHash);

        return new Usuario
        {
            Id = Guid.CreateVersion7(),
            PersonalId = personalId,
            ClaveHash = claveHash.Trim(),
            VersionToken = 1,
            IntentosFallidos = 0,
            InhabilitadoPorFaltas = false,
            Activo = true,
            FechaCreacion = DateTime.UtcNow
        };
    }

    public void CambiarClave(string claveHash)
    {
        ValidarClaveHash(claveHash);

        ClaveHash = claveHash.Trim();
        VersionToken++;
        FechaActualizacion = DateTime.UtcNow;
    }

    public void InvalidarSesiones()
    {
        VersionToken++;
        FechaActualizacion = DateTime.UtcNow;
    }

    public bool EstaBloqueado(DateTime ahora)
    {
        if (!BloqueadoHasta.HasValue)
            return false;

        return BloqueadoHasta.Value > ahora;
    }

    public void RegistrarAccesoExitoso(DateTime ahora)
    {
        if (EstaBloqueado(ahora))
            throw new DomainException("El usuario está bloqueado.");

        if (!Activo)
            throw new DomainException("El usuario está inactivo.");

        UltimoAcceso = ahora;
        IntentosFallidos = 0;
        BloqueadoHasta = null;
        FechaActualizacion = ahora;
    }

    public void RegistrarIntentoFallido(DateTime ahora)
    {
        if (EstaBloqueado(ahora))
            throw new DomainException("El usuario está bloqueado.");

        if (BloqueadoHasta.HasValue && BloqueadoHasta.Value <= ahora)
        {
            BloqueadoHasta = null;
            IntentosFallidos = 0;
        }

        IntentosFallidos++;

        if (IntentosFallidos >= MaximoIntentosFallidos)
            BloqueadoHasta = ahora.AddMinutes(MinutosBloqueo);

        FechaActualizacion = ahora;
    }

    public void InhabilitarPorFaltas()
    {
        if (InhabilitadoPorFaltas)
            return;

        InhabilitadoPorFaltas = true;
        VersionToken++;
        FechaActualizacion = DateTime.UtcNow;
    }

    public void RehabilitarCuenta()
    {
        InhabilitadoPorFaltas = false;
        Activo = true;
        IntentosFallidos = 0;
        BloqueadoHasta = null;
        FechaActualizacion = DateTime.UtcNow;
    }

    public void Activar()
    {
        if (Activo)
            return;

        Activo = true;
        FechaActualizacion = DateTime.UtcNow;
    }

    public void Desactivar()
    {
        if (!Activo)
            return;

        Activo = false;
        VersionToken++;
        FechaActualizacion = DateTime.UtcNow;
    }

    public void AsignarPersonal(Personal personal)
    {
        if (personal is null)
            throw new DomainException("El personal es obligatorio.");

        if (personal.Id != PersonalId)
            throw new DomainException("El personal no coincide con el usuario.");

        Personal = personal;
    }

    public void AsignarRol(UsuarioRol rol)
    {
        if (rol is null)
            throw new DomainException("El rol es obligatorio.");

        if (rol.UsuarioId != Id)
            throw new DomainException("El rol no pertenece al usuario.");

        _roles.Add(rol);
    }

    public void AgregarRefreshToken(RefreshToken refreshToken)
    {
        if (refreshToken is null)
            throw new DomainException("El token es obligatorio.");

        if (refreshToken.UsuarioId != Id)
            throw new DomainException("El token no pertenece al usuario.");

        _refreshTokens.Add(refreshToken);
    }

    public void AgregarTokenRecuperacion(TokenRecuperacion tokenRecuperacion)
    {
        if (tokenRecuperacion is null)
            throw new DomainException("El token de recuperación es obligatorio.");

        if (tokenRecuperacion.UsuarioId != Id)
            throw new DomainException("El token de recuperación no pertenece al usuario.");

        _tokensRecuperacion.Add(tokenRecuperacion);
    }

    private static void Validar(Guid personalId, string claveHash)
    {
        if (personalId == Guid.Empty)
            throw new DomainException("El personal es obligatorio.");

        ValidarClaveHash(claveHash);
    }

    private static void ValidarClaveHash(string claveHash)
    {
        if (string.IsNullOrWhiteSpace(claveHash))
            throw new DomainException("La clave hash es obligatoria.");

        if (claveHash.Trim().Length > LongitudMaximaClaveHash)
            throw new DomainException($"La clave hash no puede superar {LongitudMaximaClaveHash} caracteres.");
    }
}
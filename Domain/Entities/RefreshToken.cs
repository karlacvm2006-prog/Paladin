using Domain.Exceptions;

namespace Domain.Entities;

public sealed class RefreshToken
{
    public const int LongitudTokenHash = 64;

    public Guid Id { get; private set; }
    public Guid UsuarioId { get; private set; }
    public Usuario Usuario { get; private set; } = null!;
    public string TokenHash { get; private set; } = string.Empty;
    public DateTime ExpiraEn { get; private set; }
    public DateTime CreadoEn { get; private set; }
    public DateTime? RevocadoEn { get; private set; }
    public string? ReemplazadoPorHash { get; private set; }

    private RefreshToken() { }

    public static RefreshToken Crear(Guid usuarioId, string tokenHash, DateTime expiraEn)
    {
        var ahora = DateTime.UtcNow;
        Validar(usuarioId, tokenHash, expiraEn, ahora);

        return new RefreshToken
        {
            Id = Guid.CreateVersion7(),
            UsuarioId = usuarioId,
            TokenHash = tokenHash.Trim().ToLowerInvariant(),
            ExpiraEn = expiraEn,
            CreadoEn = ahora
        };
    }

    public void MarcarReemplazado(string reemplazadoPorHash)
    {
        if (RevocadoEn.HasValue)
            throw new DomainException("El token está revocado.");

        if (ReemplazadoPorHash is not null)
            throw new DomainException("El token ya fue reemplazado.");

        ValidarHash(reemplazadoPorHash);

        ReemplazadoPorHash = reemplazadoPorHash.Trim().ToLowerInvariant();
    }

    public void Revocar(DateTime ahora)
    {
        if (RevocadoEn.HasValue)
            return;

        RevocadoEn = ahora;
    }

    public void AsignarUsuario(Usuario usuario)
    {
        if (usuario is null)
            throw new DomainException("El usuario es obligatorio.");

        if (usuario.Id != UsuarioId)
            throw new DomainException("El usuario no coincide con el token.");

        Usuario = usuario;
    }

    private static void Validar(Guid usuarioId, string tokenHash, DateTime expiraEn, DateTime ahora)
    {
        if (usuarioId == Guid.Empty)
            throw new DomainException("El usuario es obligatorio.");

        ValidarHash(tokenHash);

        if (expiraEn <= ahora)
            throw new DomainException("El token debe tener una fecha de expiración futura.");
    }

    private static void ValidarHash(string tokenHash)
    {
        if (string.IsNullOrWhiteSpace(tokenHash))
            throw new DomainException("El hash del token es obligatorio.");

        var limpio = tokenHash.Trim();

        if (limpio.Length != LongitudTokenHash)
            throw new DomainException($"El hash del token debe tener {LongitudTokenHash} caracteres.");
    }
}
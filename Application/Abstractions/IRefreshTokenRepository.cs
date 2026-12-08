using Domain.Entities;

namespace Application.Abstractions;

public interface IRefreshTokenRepository
{
    void Agregar(RefreshToken tokenNuevo);
    Task<RefreshToken?> ObtenerPorHash(string tokenHash, CancellationToken ct = default);
    void Actualizar(RefreshToken token);
    Task RevocarTokensActivosDeUsuario(Guid usuarioId, DateTime ahora, CancellationToken ct = default);
}

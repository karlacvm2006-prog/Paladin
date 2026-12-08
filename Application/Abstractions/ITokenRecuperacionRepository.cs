using Domain.Entities;

namespace Application.Abstractions;

public interface ITokenRecuperacionRepository
{
    void Agregar(TokenRecuperacion tokenNuevo);
    Task<TokenRecuperacion?> ObtenerPorHash(string tokenHash, CancellationToken ct = default);
    void Actualizar(TokenRecuperacion token);
    Task InvalidarTokensActivosDeUsuario(Guid usuarioId, DateTime ahora, CancellationToken ct = default);
}

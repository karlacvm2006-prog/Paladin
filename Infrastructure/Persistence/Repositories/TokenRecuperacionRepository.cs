using Application.Abstractions;
using Domain.Entities;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class TokenRecuperacionRepository : ITokenRecuperacionRepository
{
    private readonly ApplicationDbContext _context;

    public TokenRecuperacionRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public void Agregar(TokenRecuperacion tokenNuevo)
    {
        _context.TokensRecuperacion.Add(tokenNuevo);
    }

    public async Task<TokenRecuperacion?> ObtenerPorHash(string tokenHash, CancellationToken ct = default)
    {
        var hashLimpio = tokenHash.Trim().ToLowerInvariant();
        return await _context.TokensRecuperacion
            .Include(tr => tr.Usuario)
            .FirstOrDefaultAsync(tr => tr.TokenHash == hashLimpio, ct);
    }

    public void Actualizar(TokenRecuperacion token)
    {
        _context.TokensRecuperacion.Update(token);
    }

    public async Task InvalidarTokensActivosDeUsuario(Guid usuarioId, DateTime ahora, CancellationToken ct = default)
    {
        var activos = await _context.TokensRecuperacion
            .Where(tr => tr.UsuarioId == usuarioId && tr.UsadoEn == null && tr.ExpiraEn > ahora)
            .ToListAsync(ct);

        foreach (var token in activos)
            token.MarcarUsado(ahora);
    }
}

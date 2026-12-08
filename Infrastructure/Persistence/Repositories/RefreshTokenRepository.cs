using Application.Abstractions;
using Domain.Entities;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class RefreshTokenRepository : IRefreshTokenRepository
{
    private readonly ApplicationDbContext _context;

    public RefreshTokenRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public void Agregar(RefreshToken tokenNuevo)
    {
        _context.RefreshTokens.Add(tokenNuevo);
    }

    public async Task<RefreshToken?> ObtenerPorHash(string tokenHash, CancellationToken ct = default)
    {
        var hashLimpio = tokenHash.Trim().ToLowerInvariant();
        return await _context.RefreshTokens
            .Include(rt => rt.Usuario)
                .ThenInclude(u => u.Personal)
            .Include(rt => rt.Usuario)
                .ThenInclude(u => u.Roles)
                    .ThenInclude(ur => ur.Rol)
                        .ThenInclude(r => r.PermisosRoles)
                            .ThenInclude(rp => rp.Permiso)
            .FirstOrDefaultAsync(rt => rt.TokenHash == hashLimpio, ct);
    }

    public void Actualizar(RefreshToken token)
    {
        _context.RefreshTokens.Update(token);
    }

    public async Task RevocarTokensActivosDeUsuario(Guid usuarioId, DateTime ahora, CancellationToken ct = default)
    {
        var activos = await _context.RefreshTokens
            .Where(rt => rt.UsuarioId == usuarioId && rt.RevocadoEn == null && rt.ReemplazadoPorHash == null)
            .ToListAsync(ct);

        foreach (var token in activos)
            token.Revocar(ahora);
    }
}

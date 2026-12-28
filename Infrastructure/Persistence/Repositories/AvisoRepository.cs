using Application.Abstractions;
using Domain.Entities;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class AvisoRepository : IAvisoRepository
{
    private readonly ApplicationDbContext _context;

    public AvisoRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public void Agregar(Aviso avisoNuevo)
    {
        _context.Avisos.Add(avisoNuevo);
    }

    public async Task<Aviso?> ObtenerPorId(Guid id, CancellationToken ct = default)
    {
        return await _context.Avisos
            .Include(a => a.Lecturas)
            .FirstOrDefaultAsync(a => a.Id == id, ct);
    }

    public async Task<List<Aviso>> ObtenerTodosParaAdmin(CancellationToken ct = default)
    {
        return await _context.Avisos
            .AsNoTracking()
            .Include(a => a.AutorUsuario)
                .ThenInclude(u => u.Personal)
            .Include(a => a.DestinatarioUsuario)
                .ThenInclude(u => u!.Personal)
            .Include(a => a.Lecturas)
            .Where(a => a.Activo)
            .OrderByDescending(a => a.FechaCreacion)
            .ToListAsync(ct);
    }

    public async Task<List<Aviso>> ObtenerBandejaPreparador(Guid usuarioId, CancellationToken ct = default)
    {
        return await _context.Avisos
            .AsNoTracking()
            .Include(a => a.AutorUsuario)
                .ThenInclude(u => u.Personal)
            .Include(a => a.Lecturas.Where(l => l.UsuarioId == usuarioId))
            .Where(a => a.Activo && (a.EsGlobal || a.DestinatarioUsuarioId == usuarioId))
            .OrderByDescending(a => a.FechaCreacion)
            .ToListAsync(ct);
    }

    public void Actualizar(Aviso aviso)
    {
        _context.Avisos.Update(aviso);
    }
}

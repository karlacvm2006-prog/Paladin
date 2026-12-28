using Application.Abstractions;
using Domain.Entities;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class LecturaAvisoRepository : ILecturaAvisoRepository
{
    private readonly ApplicationDbContext _context;

    public LecturaAvisoRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public void Agregar(LecturaAviso lecturaNueva)
    {
        _context.LecturasAvisos.Add(lecturaNueva);
    }

    public async Task<LecturaAviso?> ObtenerPorIds(Guid avisoId, Guid usuarioId, CancellationToken ct = default)
    {
        return await _context.LecturasAvisos
            .FirstOrDefaultAsync(l => l.AvisoId == avisoId && l.UsuarioId == usuarioId, ct);
    }

    public async Task<int> ContarLecturasPorAviso(Guid avisoId, CancellationToken ct = default)
    {
        return await _context.LecturasAvisos
            .AsNoTracking()
            .CountAsync(l => l.AvisoId == avisoId, ct);
    }
}

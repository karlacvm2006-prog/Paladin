using Application.Abstractions;
using Domain.Entities;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class PermisoRepository : IPermisoRepository
{
    private readonly ApplicationDbContext _context;

    public PermisoRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public void Agregar(Permiso permisoNuevo)
    {
        _context.Permisos.Add(permisoNuevo);
    }

    public async Task<List<Permiso>> ObtenerTodos(CancellationToken ct = default)
    {
        return await _context.Permisos.AsNoTracking().ToListAsync(ct);
    }

    public async Task<Permiso?> ObtenerPorId(Guid id, CancellationToken ct = default)
    {
        return await _context.Permisos.FirstOrDefaultAsync(p => p.Id == id, ct);
    }

    public void Actualizar(Permiso permiso)
    {
        _context.Permisos.Update(permiso);
    }
}

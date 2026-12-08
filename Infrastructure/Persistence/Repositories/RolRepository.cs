using Application.Abstractions;
using Domain.Entities;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class RolRepository : IRolRepository
{
    private readonly ApplicationDbContext _context;

    public RolRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public void Agregar(Rol rolNuevo)
    {
        _context.Roles.Add(rolNuevo);
    }

    public async Task<List<Rol>> ObtenerTodos(CancellationToken ct = default)
    {
        return await _context.Roles.AsNoTracking().ToListAsync(ct);
    }

    public async Task<Rol?> ObtenerPorId(Guid id, CancellationToken ct = default)
    {
        return await _context.Roles.FirstOrDefaultAsync(r => r.Id == id, ct);
    }

    public async Task<Rol?> ObtenerPorNombre(string nombre, CancellationToken ct = default)
    {
        var nombreNormalizado = nombre.Trim().ToUpperInvariant();
        return await _context.Roles.FirstOrDefaultAsync(r => r.Nombre == nombreNormalizado, ct);
    }

    public void Actualizar(Rol rol)
    {
        _context.Roles.Update(rol);
    }
}

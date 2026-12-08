using Application.Abstractions;
using Domain.Entities;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class PersonalRepository : IPersonalRepository
{
    private readonly ApplicationDbContext _context;

    public PersonalRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public void Agregar(Personal personalNuevo)
    {
        _context.Personales.Add(personalNuevo);
    }

    public async Task<List<Personal>> ObtenerTodos(CancellationToken ct = default)
    {
        return await _context.Personales.AsNoTracking().ToListAsync(ct);
    }

    public async Task<Personal?> ObtenerPorId(Guid id, CancellationToken ct = default)
    {
        return await _context.Personales.FirstOrDefaultAsync(p => p.Id == id, ct);
    }

    public void Actualizar(Personal personal)
    {
        _context.Personales.Update(personal);
    }

    public void Eliminar(Personal personal)
    {
        _context.Personales.Remove(personal);
    }
}

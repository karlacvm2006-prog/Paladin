using Application.Abstractions;
using Domain.Entities;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class UsuarioRolRepository : IUsuarioRolRepository
{
    private readonly ApplicationDbContext _context;

    public UsuarioRolRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public void Agregar(UsuarioRol asignacionNueva)
    {
        _context.UsuariosRoles.Add(asignacionNueva);
    }

    public async Task<UsuarioRol?> ObtenerPorIds(Guid usuarioId, Guid rolId, CancellationToken ct = default)
    {
        return await _context.UsuariosRoles
            .Include(ur => ur.Usuario)
            .Include(ur => ur.Rol)
            .FirstOrDefaultAsync(ur => ur.UsuarioId == usuarioId && ur.RolId == rolId, ct);
    }

    public async Task<List<UsuarioRol>> ObtenerPorUsuarioId(Guid usuarioId, CancellationToken ct = default)
    {
        return await _context.UsuariosRoles
            .AsNoTracking()
            .Include(ur => ur.Rol)
            .Where(ur => ur.UsuarioId == usuarioId)
            .ToListAsync(ct);
    }

    public void Actualizar(UsuarioRol asignacion)
    {
        _context.UsuariosRoles.Update(asignacion);
    }
}

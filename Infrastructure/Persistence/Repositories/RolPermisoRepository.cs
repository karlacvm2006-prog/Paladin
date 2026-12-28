using Application.Abstractions;
using Domain.Entities;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class RolPermisoRepository : IRolPermisoRepository
{
    private readonly ApplicationDbContext _context;

    public RolPermisoRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public void Agregar(RolPermiso asignacionNueva)
    {
        _context.RolesPermisos.Add(asignacionNueva);
    }

    public async Task<RolPermiso?> ObtenerPorIds(Guid rolId, Guid permisoId, CancellationToken ct = default)
    {
        return await _context.RolesPermisos
            .Include(rp => rp.Rol)
            .FirstOrDefaultAsync(rp => rp.RolId == rolId && rp.PermisoId == permisoId, ct);
    }

    public async Task<List<RolPermiso>> ObtenerPorRolId(Guid rolId, CancellationToken ct = default)
    {
        return await _context.RolesPermisos
            .AsNoTracking()
            .Include(rp => rp.Permiso)
            .Where(rp => rp.RolId == rolId)
            .ToListAsync(ct);
    }

    public void Actualizar(RolPermiso asignacion)
    {
        _context.RolesPermisos.Update(asignacion);
    }
}

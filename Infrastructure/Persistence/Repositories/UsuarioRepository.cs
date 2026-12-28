using Application.Abstractions;
using Domain.Entities;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly ApplicationDbContext _context;

    public UsuarioRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public void Agregar(Usuario usuarioNuevo)
    {
        _context.Usuarios.Add(usuarioNuevo);
    }

    public async Task<List<Usuario>> ObtenerTodosConDatos(CancellationToken ct = default)
    {
        return await _context.Usuarios
            .AsNoTracking()
            .Include(u => u.Personal)
            .Include(u => u.Roles)
                .ThenInclude(ur => ur.Rol)
            .ToListAsync(ct);
    }

    public async Task<Usuario?> ObtenerPorId(Guid id, CancellationToken ct = default)
    {
        return await _context.Usuarios.FirstOrDefaultAsync(u => u.Id == id, ct);
    }

    public async Task<Usuario?> ObtenerPorCorreoConDatos(string correo, CancellationToken ct = default)
    {
        var correoNormalizado = correo.Trim().ToLowerInvariant();

        return await _context.Usuarios
            .Include(u => u.Personal)
            .Include(u => u.Roles)
                .ThenInclude(ur => ur.Rol)
                    .ThenInclude(r => r.PermisosRoles)
                        .ThenInclude(rp => rp.Permiso)
            .FirstOrDefaultAsync(u => u.Personal.Correo == correoNormalizado, ct);
    }

    public async Task<Usuario?> ObtenerPorCedulaConDatos(string cedula, CancellationToken ct = default)
    {
        return await _context.Usuarios
            .Include(u => u.Personal)
            .Include(u => u.Roles)
                .ThenInclude(ur => ur.Rol)
                    .ThenInclude(r => r.PermisosRoles)
                        .ThenInclude(rp => rp.Permiso)
            .FirstOrDefaultAsync(u => u.Personal.Cedula == cedula, ct);
    }

    public async Task<Usuario?> ObtenerPorIdConDatos(Guid id, CancellationToken ct = default)
    {
        return await _context.Usuarios
            .Include(u => u.Personal)
            .Include(u => u.Roles)
                .ThenInclude(ur => ur.Rol)
                    .ThenInclude(r => r.PermisosRoles)
                        .ThenInclude(rp => rp.Permiso)
            .FirstOrDefaultAsync(u => u.Id == id, ct);
    }

    public async Task<bool> TieneCuenta(Guid personalId, CancellationToken ct = default)
    {
        return await _context.Usuarios.AnyAsync(u => u.PersonalId == personalId, ct);
    }

    public async Task<bool> HayOtroAdministrador(Guid personalId, CancellationToken ct = default)
    {
        return await _context.Usuarios.AnyAsync(u => u.PersonalId != personalId
            && u.Activo && u.Personal.Activo && !u.InhabilitadoPorFaltas
            && u.Roles.Any(ur => ur.Activo && ur.Rol.Nombre == Rol.Administrador), ct);
    }

    public async Task Recargar(Usuario usuario, CancellationToken ct = default)
    {
        await _context.Entry(usuario).ReloadAsync(ct);
    }

    public void Actualizar(Usuario usuario)
    {
        _context.Usuarios.Update(usuario);
    }
}

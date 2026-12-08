using Domain.Exceptions;

namespace Domain.Entities;

public sealed class RolPermiso
{
    public Guid RolId { get; private set; }
    public Rol Rol { get; private set; } = null!;
    public Guid PermisoId { get; private set; }
    public Permiso Permiso { get; private set; } = null!;
    public bool Activo { get; private set; }
    public DateTime FechaCreacion { get; private set; }
    public DateTime? FechaActualizacion { get; private set; }

    private RolPermiso() { }

    public static RolPermiso Crear(Guid rolId, Guid permisoId)
    {
        Validar(rolId, permisoId);

        return new RolPermiso
        {
            RolId = rolId,
            PermisoId = permisoId,
            Activo = true,
            FechaCreacion = DateTime.UtcNow
        };
    }

    public void Activar()
    {
        if (Activo)
            return;

        Activo = true;
        FechaActualizacion = DateTime.UtcNow;
    }

    public void Desactivar()
    {
        if (!Activo)
            return;

        Activo = false;
        FechaActualizacion = DateTime.UtcNow;
    }

    public void AsignarRol(Rol rol)
    {
        if (rol is null)
            throw new DomainException("El rol es obligatorio.");

        if (rol.Id != RolId)
            throw new DomainException("El rol no coincide con la asignación.");

        Rol = rol;
    }

    public void AsignarPermiso(Permiso permiso)
    {
        if (permiso is null)
            throw new DomainException("El permiso es obligatorio.");

        if (permiso.Id != PermisoId)
            throw new DomainException("El permiso no coincide con la asignación.");

        Permiso = permiso;
    }

    private static void Validar(Guid rolId, Guid permisoId)
    {
        if (rolId == Guid.Empty)
            throw new DomainException("El rol es obligatorio.");

        if (permisoId == Guid.Empty)
            throw new DomainException("El permiso es obligatorio.");
    }
}

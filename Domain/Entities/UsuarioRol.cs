using Domain.Exceptions;

namespace Domain.Entities;

public sealed class UsuarioRol
{
    public Guid UsuarioId { get; private set; }
    public Usuario Usuario { get; private set; } = null!;
    public Guid RolId { get; private set; }
    public Rol Rol { get; private set; } = null!;
    public bool Activo { get; private set; }
    public DateTime FechaCreacion { get; private set; }
    public DateTime? FechaActualizacion { get; private set; }

    private UsuarioRol() { }

    public static UsuarioRol Crear(Guid usuarioId, Guid rolId)
    {
        Validar(usuarioId, rolId);

        return new UsuarioRol
        {
            UsuarioId = usuarioId,
            RolId = rolId,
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

    public void AsignarUsuario(Usuario usuario)
    {
        if (usuario is null)
            throw new DomainException("El usuario es obligatorio.");

        if (usuario.Id != UsuarioId)
            throw new DomainException("El usuario no coincide con la asignación.");

        Usuario = usuario;
    }

    public void AsignarRol(Rol rol)
    {
        if (rol is null)
            throw new DomainException("El rol es obligatorio.");

        if (rol.Id != RolId)
            throw new DomainException("El rol no coincide con la asignación.");

        Rol = rol;
    }

    private static void Validar(Guid usuarioId, Guid rolId)
    {
        if (usuarioId == Guid.Empty)
            throw new DomainException("El usuario es obligatorio.");

        if (rolId == Guid.Empty)
            throw new DomainException("El rol es obligatorio.");
    }
}
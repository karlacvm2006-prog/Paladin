using Domain.Exceptions;

namespace Domain.Entities;

public sealed class Rol
{
    public const string Administrador = "ADMINISTRADOR";
    public const int LongitudMaximaNombre = 150;
    public const int LongitudMaximaDescripcion = 200;

    private readonly List<UsuarioRol> _usuariosRoles = new();
    private readonly List<RolPermiso> _permisosRoles = new();

    public Guid Id { get; private set; }
    public string Nombre { get; private set; } = string.Empty;
    public string? Descripcion { get; private set; }
    public bool Activo { get; private set; }
    public DateTime FechaCreacion { get; private set; }
    public DateTime? FechaActualizacion { get; private set; }

    public IReadOnlyCollection<UsuarioRol> UsuariosRoles => _usuariosRoles;
    public IReadOnlyCollection<RolPermiso> PermisosRoles => _permisosRoles;

    private Rol() { }

    public static Rol Crear(string nombre, string? descripcion)
    {
        var (nombreLimpio, descripcionLimpia) = Validar(nombre, descripcion);

        return new Rol
        {
            Id = Guid.CreateVersion7(),
            Nombre = nombreLimpio.ToUpperInvariant(),
            Descripcion = descripcionLimpia,
            Activo = true,
            FechaCreacion = DateTime.UtcNow
        };
    }

    public void Actualizar(string nombre, string? descripcion)
    {
        var (nombreLimpio, descripcionLimpia) = Validar(nombre, descripcion);

        if (Nombre == Administrador && nombreLimpio.ToUpperInvariant() != Administrador)
            throw new DomainException("El rol de administrador no puede cambiar de nombre.");

        Nombre = nombreLimpio.ToUpperInvariant();
        Descripcion = descripcionLimpia;
        FechaActualizacion = DateTime.UtcNow;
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
        if (Nombre == Administrador)
            throw new DomainException("El rol de administrador no se puede desactivar.");

        if (!Activo)
            return;

        Activo = false;
        FechaActualizacion = DateTime.UtcNow;
    }

    public void AsignarUsuario(UsuarioRol usuarioRol)
    {
        if (usuarioRol is null)
            throw new DomainException("La asignación de usuario es obligatoria.");

        if (usuarioRol.RolId != Id)
            throw new DomainException("La asignación no pertenece al rol.");

        _usuariosRoles.Add(usuarioRol);
    }

    public void AgregarPermiso(RolPermiso rolPermiso)
    {
        if (rolPermiso is null)
            throw new DomainException("La asignación de permiso es obligatoria.");

        if (rolPermiso.RolId != Id)
            throw new DomainException("La asignación no pertenece al rol.");

        _permisosRoles.Add(rolPermiso);
    }

    private static (string Nombre, string? Descripcion) Validar(string nombre, string? descripcion)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new DomainException("El nombre del rol es obligatorio.");

        var nombreLimpio = nombre.Trim();

        if (nombreLimpio.Length > LongitudMaximaNombre)
            throw new DomainException($"El nombre del rol no debe exceder {LongitudMaximaNombre} caracteres.");

        string? descripcionLimpia = null;

        if (!string.IsNullOrWhiteSpace(descripcion))
        {
            descripcionLimpia = descripcion.Trim();

            if (descripcionLimpia.Length > LongitudMaximaDescripcion)
                throw new DomainException($"La descripción del rol no debe exceder {LongitudMaximaDescripcion} caracteres.");
        }

        return (nombreLimpio, descripcionLimpia);
    }
}
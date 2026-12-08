using Domain.Exceptions;

namespace Domain.Entities;

public sealed class Permiso
{
    public const int LongitudMaximaEtiqueta = 150;
    public const int LongitudMaximaCodigo = 100;
    public const int LongitudMaximaDescripcion = 200;

    private readonly List<RolPermiso> _rolesPermisos = new();

    public Guid Id { get; private set; }
    public string Etiqueta { get; private set; } = string.Empty;
    public string Codigo { get; private set; } = string.Empty;
    public string? Descripcion { get; private set; }
    public bool Activo { get; private set; }
    public DateTime FechaCreacion { get; private set; }
    public DateTime? FechaActualizacion { get; private set; }

    public IReadOnlyCollection<RolPermiso> RolesPermisos => _rolesPermisos;

    private Permiso() { }

    public static Permiso Crear(string etiqueta, string codigo, string? descripcion)
    {
        var (etiquetaLimpia, codigoLimpio, descripcionLimpia) = Validar(etiqueta, codigo, descripcion);

        return new Permiso
        {
            Id = Guid.CreateVersion7(),
            Etiqueta = etiquetaLimpia,
            Codigo = codigoLimpio.ToLowerInvariant(),
            Descripcion = descripcionLimpia,
            Activo = true,
            FechaCreacion = DateTime.UtcNow
        };
    }

    public void Actualizar(string etiqueta, string codigo, string? descripcion)
    {
        var (etiquetaLimpia, codigoLimpio, descripcionLimpia) = Validar(etiqueta, codigo, descripcion);

        Etiqueta = etiquetaLimpia;
        Codigo = codigoLimpio.ToLowerInvariant();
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
        if (!Activo)
            return;

        Activo = false;
        FechaActualizacion = DateTime.UtcNow;
    }

    public void AgregarRol(RolPermiso rolPermiso)
    {
        if (rolPermiso is null)
            throw new DomainException("La asignación de rol es obligatoria.");

        if (rolPermiso.PermisoId != Id)
            throw new DomainException("La asignación no pertenece al permiso.");

        _rolesPermisos.Add(rolPermiso);
    }

    private static (string Etiqueta, string Codigo, string? Descripcion) Validar(string etiqueta, string codigo, string? descripcion)
    {
        if (string.IsNullOrWhiteSpace(etiqueta))
            throw new DomainException("La etiqueta es obligatoria.");

        var etiquetaLimpia = etiqueta.Trim();

        if (etiquetaLimpia.Length > LongitudMaximaEtiqueta)
            throw new DomainException($"La etiqueta no debe exceder {LongitudMaximaEtiqueta} caracteres.");

        if (string.IsNullOrWhiteSpace(codigo))
            throw new DomainException("El código es obligatorio.");

        var codigoLimpio = codigo.Trim();

        if (codigoLimpio.Length > LongitudMaximaCodigo)
            throw new DomainException($"El código no debe exceder {LongitudMaximaCodigo} caracteres.");

        string? descripcionLimpia = null;

        if (!string.IsNullOrWhiteSpace(descripcion))
        {
            descripcionLimpia = descripcion.Trim();

            if (descripcionLimpia.Length > LongitudMaximaDescripcion)
                throw new DomainException($"La descripción no debe exceder {LongitudMaximaDescripcion} caracteres.");
        }

        return (etiquetaLimpia, codigoLimpio, descripcionLimpia);
    }
}
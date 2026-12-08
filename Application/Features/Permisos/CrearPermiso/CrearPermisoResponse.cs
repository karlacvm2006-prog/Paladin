namespace Application.Features.Permisos.CrearPermiso;

public sealed record CrearPermisoResponse(Guid Id, string Etiqueta, string Codigo, string? Descripcion, bool Activo, DateTime FechaCreacion);

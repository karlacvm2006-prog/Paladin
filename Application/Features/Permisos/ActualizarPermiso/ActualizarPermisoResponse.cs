namespace Application.Features.Permisos.ActualizarPermiso;

public sealed record ActualizarPermisoResponse(Guid Id, string Etiqueta, string Codigo, string? Descripcion, bool Activo, DateTime FechaCreacion, DateTime? FechaActualizacion);

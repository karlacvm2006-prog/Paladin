namespace Application.Features.Permisos.ObtenerPermisos;

public sealed record ObtenerPermisosResponse(Guid Id, string Etiqueta, string Codigo, string? Descripcion, bool Activo, DateTime FechaCreacion, DateTime? FechaActualizacion);

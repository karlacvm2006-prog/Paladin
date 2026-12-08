namespace Application.Features.Permisos.ObtenerPermisoPorId;

public sealed record ObtenerPermisoPorIdResponse(Guid Id, string Etiqueta, string Codigo, string? Descripcion, bool Activo, DateTime FechaCreacion, DateTime? FechaActualizacion);

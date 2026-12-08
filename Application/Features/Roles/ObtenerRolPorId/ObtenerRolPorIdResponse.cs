namespace Application.Features.Roles.ObtenerRolPorId;

public sealed record ObtenerRolPorIdResponse(Guid Id, string Nombre, string? Descripcion, bool Activo, DateTime FechaCreacion, DateTime? FechaActualizacion);

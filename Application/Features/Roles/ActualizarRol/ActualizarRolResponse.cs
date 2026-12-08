namespace Application.Features.Roles.ActualizarRol;

public sealed record ActualizarRolResponse(Guid Id, string Nombre, string? Descripcion, bool Activo, DateTime FechaCreacion, DateTime? FechaActualizacion);

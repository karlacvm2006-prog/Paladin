namespace Application.Features.Roles.ObtenerRoles;

public sealed record ObtenerRolesResponse(Guid Id, string Nombre, string? Descripcion, bool Activo, DateTime FechaCreacion, DateTime? FechaActualizacion);

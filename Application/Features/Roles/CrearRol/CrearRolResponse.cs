namespace Application.Features.Roles.CrearRol;

public sealed record CrearRolResponse(Guid Id, string Nombre, string? Descripcion, bool Activo, DateTime FechaCreacion);

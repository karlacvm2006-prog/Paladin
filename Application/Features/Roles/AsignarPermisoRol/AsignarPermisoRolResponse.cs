namespace Application.Features.Roles.AsignarPermisoRol;

public sealed record AsignarPermisoRolResponse(Guid RolId, Guid PermisoId, bool Activo, DateTime FechaCreacion);

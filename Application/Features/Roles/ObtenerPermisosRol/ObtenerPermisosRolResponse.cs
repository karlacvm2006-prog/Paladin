namespace Application.Features.Roles.ObtenerPermisosRol;

public sealed record ObtenerPermisosRolResponse(Guid PermisoId, string Etiqueta, string Codigo, bool Activo);

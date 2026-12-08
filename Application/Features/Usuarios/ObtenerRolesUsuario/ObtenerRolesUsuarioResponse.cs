namespace Application.Features.Usuarios.ObtenerRolesUsuario;

public sealed record ObtenerRolesUsuarioResponse(Guid RolId, string Nombre, bool Activo);

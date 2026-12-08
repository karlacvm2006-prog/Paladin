namespace Application.Features.Usuarios.AsignarRolUsuario;

public sealed record AsignarRolUsuarioResponse(Guid UsuarioId, Guid RolId, bool Activo, DateTime FechaCreacion);

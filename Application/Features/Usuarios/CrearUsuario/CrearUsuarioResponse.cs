namespace Application.Features.Usuarios.CrearUsuario;

public sealed record CrearUsuarioResponse(Guid Id, Guid PersonalId, int VersionToken, bool Activo, DateTime FechaCreacion);

namespace Application.Features.Usuarios.CrearUsuario;

public sealed record CrearUsuarioRequest(Guid PersonalId, string Contraseña);

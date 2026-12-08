namespace Application.Features.Login.RegistrarUsuario;

public sealed record RegistrarUsuarioResponse
(
    Guid UsuarioId,
    Guid PersonalId,
    string Cedula,
    string Correo,
    string RolAsignado
);

namespace Application.Features.Login.RegistrarUsuario;

public sealed record RegistrarUsuarioRequest
(
    string Cedula,
    string Nombres,
    string Apellidos,
    string Correo,
    string? Telefono,
    string? Direccion,
    string Contraseña
);
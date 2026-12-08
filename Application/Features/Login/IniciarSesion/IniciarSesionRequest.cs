namespace Application.Features.Login.IniciarSesion;

public sealed record IniciarSesionRequest
(
    string Correo,
    string Contraseña
);
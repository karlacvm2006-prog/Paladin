namespace Application.Features.Personales.ActualizarPersonal;

public sealed record ActualizarPersonalRequest
(
    string Cedula,
    string Nombres,
    string Apellidos,
    string Correo,
    string? Telefono,
    string? Direccion
);

namespace Application.Features.Personales.CrearPersonal;

public sealed record CrearPersonalRequest
(
    string Cedula,
    string Nombres,
    string Apellidos,
    string Correo,
    string? Telefono,
    string? Direccion
);

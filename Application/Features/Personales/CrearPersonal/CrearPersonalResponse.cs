namespace Application.Features.Personales.CrearPersonal;

public sealed record CrearPersonalResponse
(
    Guid Id,
    string Cedula,
    string Nombres,
    string Apellidos,
    string Correo,
    string? Telefono,
    string? Direccion,
    bool Activo,
    DateTime FechaCreacion
);

namespace Application.Features.Personales.ActualizarPersonal;

public sealed record ActualizarPersonalResponse
(
    Guid Id,
    string Cedula,
    string Nombres,
    string Apellidos,
    string Correo,
    string? Telefono,
    string? Direccion,
    bool Activo,
    DateTime FechaCreacion,
    DateTime? FechaActualizacion
);

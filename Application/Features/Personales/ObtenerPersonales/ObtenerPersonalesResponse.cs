namespace Application.Features.Personales.ObtenerPersonales;

public sealed record ObtenerPersonalesResponse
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

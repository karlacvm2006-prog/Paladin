namespace Application.Features.Personales.ObtenerPersonalPorId;

public sealed record ObtenerPersonalPorIdResponse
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

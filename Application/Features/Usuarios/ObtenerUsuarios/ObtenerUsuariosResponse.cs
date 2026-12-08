namespace Application.Features.Usuarios.ObtenerUsuarios;

public sealed record ObtenerUsuariosResponse
(
    Guid Id,
    Guid PersonalId,
    string Cedula,
    string NombreCompleto,
    string Correo,
    bool Activo,
    bool InhabilitadoPorFaltas,
    DateTime? UltimoAcceso,
    List<string> Roles
);

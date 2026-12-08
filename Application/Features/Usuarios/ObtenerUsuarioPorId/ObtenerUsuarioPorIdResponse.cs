namespace Application.Features.Usuarios.ObtenerUsuarioPorId;

public sealed record ObtenerUsuarioPorIdResponse
(
    Guid Id,
    Guid PersonalId,
    string Cedula,
    string NombreCompleto,
    string Correo,
    int VersionToken,
    int IntentosFallidos,
    DateTime? BloqueadoHasta,
    bool InhabilitadoPorFaltas,
    bool Activo,
    DateTime? UltimoAcceso,
    List<string> Roles,
    List<string> Permisos
);

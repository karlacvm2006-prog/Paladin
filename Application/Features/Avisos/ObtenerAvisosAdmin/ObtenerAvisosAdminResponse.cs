namespace Application.Features.Avisos.ObtenerAvisosAdmin;

public sealed record ObtenerAvisosAdminResponse(
    Guid Id,
    string Titulo,
    string Contenido,
    bool EsGlobal,
    string AutorNombre,
    string? DestinatarioNombre,
    int TotalLecturas,
    DateTime FechaCreacion);
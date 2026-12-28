namespace Application.Features.Avisos.CrearAviso;

public sealed record CrearAvisoResponse(
    Guid Id,
    Guid AutorUsuarioId,
    Guid? DestinatarioUsuarioId,
    string Titulo,
    string Contenido,
    bool EsGlobal,
    bool Activo,
    DateTime FechaCreacion);

namespace Application.Features.Avisos.CrearAviso;

public sealed record CrearAvisoRequest(
    string Titulo,
    string Contenido,
    bool EsGlobal,
    Guid? DestinatarioUsuarioId);

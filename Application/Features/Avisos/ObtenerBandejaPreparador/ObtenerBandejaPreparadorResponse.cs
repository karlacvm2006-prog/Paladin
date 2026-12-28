namespace Application.Features.Avisos.ObtenerBandejaPreparador;

public sealed record ObtenerBandejaPreparadorResponse(
    Guid Id,
    string Titulo,
    string Contenido,
    bool EsGlobal,
    string AutorNombre,
    bool Leido,
    DateTime FechaCreacion);

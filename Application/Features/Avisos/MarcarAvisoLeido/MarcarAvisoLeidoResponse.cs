namespace Application.Features.Avisos.MarcarAvisoLeido;

public sealed record MarcarAvisoLeidoResponse(
    Guid AvisoId,
    Guid UsuarioId,
    DateTime FechaLectura);

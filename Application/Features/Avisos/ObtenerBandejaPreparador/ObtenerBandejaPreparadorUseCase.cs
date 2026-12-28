using Application.Abstractions;

namespace Application.Features.Avisos.ObtenerBandejaPreparador;

public class ObtenerBandejaPreparadorUseCase
{
    private readonly IAvisoRepository _avisoRepository;
    private readonly IUsuarioActual _usuarioActual;

    public ObtenerBandejaPreparadorUseCase(
        IAvisoRepository avisoRepository,
        IUsuarioActual usuarioActual)
    {
        _avisoRepository = avisoRepository;
        _usuarioActual = usuarioActual;
    }

    public async Task<List<ObtenerBandejaPreparadorResponse>> Ejecutar(CancellationToken ct = default)
    {
        var usuarioId = _usuarioActual.UsuarioId
            ?? throw new UnauthorizedAccessException("Usuario no autenticado.");

        var avisos = await _avisoRepository.ObtenerBandejaPreparador(usuarioId, ct);

        return avisos.Select(a => new ObtenerBandejaPreparadorResponse(
            a.Id,
            a.Titulo,
            a.Contenido,
            a.EsGlobal,
            $"{a.AutorUsuario.Personal.Nombres} {a.AutorUsuario.Personal.Apellidos}".Trim(),
            a.Lecturas.Any(l => l.UsuarioId == usuarioId),
            a.FechaCreacion)).ToList();
    }
}

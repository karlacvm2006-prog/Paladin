using Application.Abstractions;

namespace Application.Features.Avisos.ObtenerAvisosAdmin;

public class ObtenerAvisosAdminUseCase
{
    private readonly IAvisoRepository _avisoRepository;

    public ObtenerAvisosAdminUseCase(IAvisoRepository avisoRepository)
    {
        _avisoRepository = avisoRepository;
    }

    public async Task<List<ObtenerAvisosAdminResponse>> Ejecutar(CancellationToken ct = default)
    {
        var avisos = await _avisoRepository.ObtenerTodosParaAdmin(ct);

        return avisos.Select(a => new ObtenerAvisosAdminResponse(
            a.Id,
            a.Titulo,
            a.Contenido,
            a.EsGlobal,
            $"{a.AutorUsuario.Personal.Nombres} {a.AutorUsuario.Personal.Apellidos}".Trim(),
            a.DestinatarioUsuario is null
                ? null
                : $"{a.DestinatarioUsuario.Personal.Nombres} {a.DestinatarioUsuario.Personal.Apellidos}".Trim(),
            a.Lecturas.Count,
            a.FechaCreacion)).ToList();
    }
}

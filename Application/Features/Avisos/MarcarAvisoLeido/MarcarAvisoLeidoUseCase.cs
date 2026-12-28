using Application.Abstractions;
using Application.Exceptions;
using Domain.Entities;

namespace Application.Features.Avisos.MarcarAvisoLeido;

public class MarcarAvisoLeidoUseCase
{
    private readonly IAvisoRepository _avisoRepository;
    private readonly ILecturaAvisoRepository _lecturaAvisoRepository;
    private readonly IUsuarioActual _usuarioActual;
    private readonly IUnitOfWork _unitOfWork;

    public MarcarAvisoLeidoUseCase(
        IAvisoRepository avisoRepository,
        ILecturaAvisoRepository lecturaAvisoRepository,
        IUsuarioActual usuarioActual,
        IUnitOfWork unitOfWork)
    {
        _avisoRepository = avisoRepository;
        _lecturaAvisoRepository = lecturaAvisoRepository;
        _usuarioActual = usuarioActual;
        _unitOfWork = unitOfWork;
    }

    public async Task<MarcarAvisoLeidoResponse> Ejecutar(MarcarAvisoLeidoRequest request, CancellationToken ct = default)
    {
        var usuarioId = _usuarioActual.UsuarioId
            ?? throw new UnauthorizedAccessException("Usuario no autenticado.");

        var aviso = await _avisoRepository.ObtenerPorId(request.AvisoId, ct)
            ?? throw new AvisoNoEncontradoException(request.AvisoId);

        if (!aviso.Activo || (!aviso.EsGlobal && aviso.DestinatarioUsuarioId != usuarioId))
            throw new AccesoAvisoDenegadoException();

        var existente = await _lecturaAvisoRepository.ObtenerPorIds(request.AvisoId, usuarioId, ct);
        if (existente is not null)
        {
            return new MarcarAvisoLeidoResponse(existente.AvisoId, existente.UsuarioId, existente.FechaLectura);
        }

        var nuevaLectura = LecturaAviso.Crear(request.AvisoId, usuarioId, DateTime.UtcNow);
        _lecturaAvisoRepository.Agregar(nuevaLectura);
        await _unitOfWork.SaveChangesAsync(ct);

        return new MarcarAvisoLeidoResponse(nuevaLectura.AvisoId, nuevaLectura.UsuarioId, nuevaLectura.FechaLectura);
    }
}

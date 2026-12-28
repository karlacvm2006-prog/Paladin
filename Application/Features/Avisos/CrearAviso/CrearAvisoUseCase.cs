using Application.Abstractions;
using Domain.Entities;

namespace Application.Features.Avisos.CrearAviso;

public class CrearAvisoUseCase
{
    private readonly IAvisoRepository _avisoRepository;
    private readonly IUsuarioActual _usuarioActual;
    private readonly IUnitOfWork _unitOfWork;

    public CrearAvisoUseCase(
        IAvisoRepository avisoRepository,
        IUsuarioActual usuarioActual,
        IUnitOfWork unitOfWork)
    {
        _avisoRepository = avisoRepository;
        _usuarioActual = usuarioActual;
        _unitOfWork = unitOfWork;
    }

    public async Task<CrearAvisoResponse> Ejecutar(CrearAvisoRequest request, CancellationToken ct = default)
    {
        var autorUsuarioId = _usuarioActual.UsuarioId
            ?? throw new UnauthorizedAccessException("Usuario no autenticado.");

        var aviso = request.EsGlobal
            ? Aviso.CrearGlobal(autorUsuarioId, request.Titulo, request.Contenido)
            : Aviso.CrearDirecto(
                autorUsuarioId,
                request.DestinatarioUsuarioId ?? Guid.Empty,
                request.Titulo,
                request.Contenido);

        _avisoRepository.Agregar(aviso);
        await _unitOfWork.SaveChangesAsync(ct);

        return new CrearAvisoResponse(
            aviso.Id,
            aviso.AutorUsuarioId,
            aviso.DestinatarioUsuarioId,
            aviso.Titulo,
            aviso.Contenido,
            aviso.EsGlobal,
            aviso.Activo,
            aviso.FechaCreacion);
    }
}

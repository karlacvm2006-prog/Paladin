using Application.Abstractions;
using Application.Exceptions;

namespace Application.Features.Usuarios.DesactivarRolUsuario;

public class DesactivarRolUsuarioUseCase
{
    private readonly IUsuarioRolRepository _usuarioRolRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DesactivarRolUsuarioUseCase(IUsuarioRolRepository usuarioRolRepository, IUnitOfWork unitOfWork)
    {
        _usuarioRolRepository = usuarioRolRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Ejecutar(Guid usuarioId, Guid rolId, CancellationToken ct = default)
    {
        var asignacion = await _usuarioRolRepository.ObtenerPorIds(usuarioId, rolId, ct)
            ?? throw new AsignacionNoEncontradaException("La asignación entre usuario y rol no existe.");

        asignacion.Desactivar();
        _usuarioRolRepository.Actualizar(asignacion);
        await _unitOfWork.SaveChangesAsync(ct);
    }
}

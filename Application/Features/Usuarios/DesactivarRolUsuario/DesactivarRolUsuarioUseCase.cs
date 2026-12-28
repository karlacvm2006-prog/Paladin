using Application.Abstractions;
using Application.Exceptions;
using Domain.Entities;

namespace Application.Features.Usuarios.DesactivarRolUsuario;

public class DesactivarRolUsuarioUseCase
{
    private readonly IUsuarioRolRepository _usuarioRolRepository;
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DesactivarRolUsuarioUseCase(IUsuarioRolRepository usuarioRolRepository, IUsuarioRepository usuarioRepository, IUnitOfWork unitOfWork)
    {
        _usuarioRolRepository = usuarioRolRepository;
        _usuarioRepository = usuarioRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Ejecutar(Guid usuarioId, Guid rolId, CancellationToken ct = default)
    {
        var asignacion = await _usuarioRolRepository.ObtenerPorIds(usuarioId, rolId, ct)
            ?? throw new AsignacionNoEncontradaException("La asignación entre usuario y rol no existe.");

        if (asignacion.Rol.Nombre == Rol.Administrador
            && !await _usuarioRepository.HayOtroAdministrador(asignacion.Usuario.PersonalId, ct))
            throw new ConflictoException("Es el único administrador activo. Asigna otro antes de continuar.");

        asignacion.Desactivar();
        _usuarioRolRepository.Actualizar(asignacion);
        await _unitOfWork.SaveChangesAsync(ct);
    }
}

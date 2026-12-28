using Application.Abstractions;
using Application.Exceptions;
using Domain.Entities;

namespace Application.Features.Roles.DesactivarPermisoRol;

public class DesactivarPermisoRolUseCase
{
    private readonly IRolPermisoRepository _rolPermisoRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DesactivarPermisoRolUseCase(IRolPermisoRepository rolPermisoRepository, IUnitOfWork unitOfWork)
    {
        _rolPermisoRepository = rolPermisoRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Ejecutar(Guid rolId, Guid permisoId, CancellationToken ct = default)
    {
        var asignacion = await _rolPermisoRepository.ObtenerPorIds(rolId, permisoId, ct)
            ?? throw new AsignacionNoEncontradaException("La asignación entre rol y permiso no existe.");

        if (asignacion.Rol.Nombre == Rol.Administrador)
            throw new ConflictoException("No se le pueden quitar permisos al rol de administrador.");

        asignacion.Desactivar();
        _rolPermisoRepository.Actualizar(asignacion);
        await _unitOfWork.SaveChangesAsync(ct);
    }
}

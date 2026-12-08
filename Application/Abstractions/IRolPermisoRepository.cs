using Domain.Entities;

namespace Application.Abstractions;

public interface IRolPermisoRepository
{
    void Agregar(RolPermiso asignacionNueva);
    Task<RolPermiso?> ObtenerPorIds(Guid rolId, Guid permisoId, CancellationToken ct = default);
    Task<List<RolPermiso>> ObtenerPorRolId(Guid rolId, CancellationToken ct = default);
    void Actualizar(RolPermiso asignacion);
}

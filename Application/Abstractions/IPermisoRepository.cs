using Domain.Entities;

namespace Application.Abstractions;

public interface IPermisoRepository
{
    void Agregar(Permiso permisoNuevo);
    Task<List<Permiso>> ObtenerTodos(CancellationToken ct = default);
    Task<Permiso?> ObtenerPorId(Guid id, CancellationToken ct = default);
    void Actualizar(Permiso permiso);
}

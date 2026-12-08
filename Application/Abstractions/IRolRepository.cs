using Domain.Entities;

namespace Application.Abstractions;

public interface IRolRepository
{
    void Agregar(Rol rolNuevo);
    Task<List<Rol>> ObtenerTodos(CancellationToken ct = default);
    Task<Rol?> ObtenerPorId(Guid id, CancellationToken ct = default);
    Task<Rol?> ObtenerPorNombre(string nombre, CancellationToken ct = default);
    void Actualizar(Rol rol);
}

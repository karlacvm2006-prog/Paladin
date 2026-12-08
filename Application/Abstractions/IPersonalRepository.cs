using Domain.Entities;

namespace Application.Abstractions;

public interface IPersonalRepository
{
    void Agregar(Personal personalNuevo);
    Task<List<Personal>> ObtenerTodos(CancellationToken ct = default);
    Task<Personal?> ObtenerPorId(Guid id, CancellationToken ct = default);
    void Actualizar(Personal personal);
    void Eliminar(Personal personal);
}

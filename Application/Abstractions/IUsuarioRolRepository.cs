using Domain.Entities;

namespace Application.Abstractions;

public interface IUsuarioRolRepository
{
    void Agregar(UsuarioRol asignacionNueva);
    Task<UsuarioRol?> ObtenerPorIds(Guid usuarioId, Guid rolId, CancellationToken ct = default);
    Task<List<UsuarioRol>> ObtenerPorUsuarioId(Guid usuarioId, CancellationToken ct = default);
    void Actualizar(UsuarioRol asignacion);
}

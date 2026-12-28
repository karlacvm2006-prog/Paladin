using Domain.Entities;

namespace Application.Abstractions;

public interface IAvisoRepository
{
    void Agregar(Aviso avisoNuevo);
    Task<Aviso?> ObtenerPorId(Guid id, CancellationToken ct = default);
    Task<List<Aviso>> ObtenerTodosParaAdmin(CancellationToken ct = default);
    Task<List<Aviso>> ObtenerBandejaPreparador(Guid usuarioId, CancellationToken ct = default);
    void Actualizar(Aviso aviso);
}

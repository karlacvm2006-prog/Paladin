using Domain.Entities;

namespace Application.Abstractions;

public interface ILecturaAvisoRepository
{
    void Agregar(LecturaAviso lecturaNueva);
    Task<LecturaAviso?> ObtenerPorIds(Guid avisoId, Guid usuarioId, CancellationToken ct = default);
    Task<int> ContarLecturasPorAviso(Guid avisoId, CancellationToken ct = default);
}

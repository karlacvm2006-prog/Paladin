using Domain.Entities;

namespace Application.Abstractions;

public interface IUsuarioRepository
{
    void Agregar(Usuario usuarioNuevo);
    Task<List<Usuario>> ObtenerTodosConDatos(CancellationToken ct = default);
    Task<Usuario?> ObtenerPorId(Guid id, CancellationToken ct = default);
    Task<Usuario?> ObtenerPorCorreoConDatos(string correo, CancellationToken ct = default);
    Task<Usuario?> ObtenerPorIdConDatos(Guid id, CancellationToken ct = default);
    void Actualizar(Usuario usuario);
}

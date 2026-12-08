using Application.Abstractions;

namespace Application.Features.Personales.ObtenerPersonales;

public class ObtenerPersonalesUseCase
{
    private readonly IPersonalRepository _personalRepository;

    public ObtenerPersonalesUseCase(IPersonalRepository personalRepository)
    {
        _personalRepository = personalRepository;
    }

    public async Task<List<ObtenerPersonalesResponse>> Ejecutar(CancellationToken ct = default)
    {
        var lista = await _personalRepository.ObtenerTodos(ct);

        return lista.Select(p => new ObtenerPersonalesResponse(
            p.Id,
            p.Cedula,
            p.Nombres,
            p.Apellidos,
            p.Correo,
            p.Telefono,
            p.Direccion,
            p.Activo,
            p.FechaCreacion,
            p.FechaActualizacion)).ToList();
    }
}

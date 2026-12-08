using Application.Abstractions;
using Application.Exceptions;

namespace Application.Features.Personales.ObtenerPersonalPorId;

public class ObtenerPersonalPorIdUseCase
{
    private readonly IPersonalRepository _personalRepository;

    public ObtenerPersonalPorIdUseCase(IPersonalRepository personalRepository)
    {
        _personalRepository = personalRepository;
    }

    public async Task<ObtenerPersonalPorIdResponse> Ejecutar(Guid id, CancellationToken ct = default)
    {
        var p = await _personalRepository.ObtenerPorId(id, ct)
            ?? throw new PersonalNoEncontradoException(id);

        return new ObtenerPersonalPorIdResponse(
            p.Id,
            p.Cedula,
            p.Nombres,
            p.Apellidos,
            p.Correo,
            p.Telefono,
            p.Direccion,
            p.Activo,
            p.FechaCreacion,
            p.FechaActualizacion);
    }
}

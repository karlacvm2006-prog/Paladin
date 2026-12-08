using Application.Abstractions;
using Application.Exceptions;

namespace Application.Features.Roles.ObtenerRolPorId;

public class ObtenerRolPorIdUseCase
{
    private readonly IRolRepository _rolRepository;

    public ObtenerRolPorIdUseCase(IRolRepository rolRepository)
    {
        _rolRepository = rolRepository;
    }

    public async Task<ObtenerRolPorIdResponse> Ejecutar(Guid id, CancellationToken ct = default)
    {
        var rol = await _rolRepository.ObtenerPorId(id, ct)
            ?? throw new RolNoEncontradoException(id);

        return new ObtenerRolPorIdResponse(
            rol.Id,
            rol.Nombre,
            rol.Descripcion,
            rol.Activo,
            rol.FechaCreacion,
            rol.FechaActualizacion);
    }
}

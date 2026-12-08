using Application.Abstractions;

namespace Application.Features.Roles.ObtenerRoles;

public class ObtenerRolesUseCase
{
    private readonly IRolRepository _rolRepository;

    public ObtenerRolesUseCase(IRolRepository rolRepository)
    {
        _rolRepository = rolRepository;
    }

    public async Task<List<ObtenerRolesResponse>> Ejecutar(CancellationToken ct = default)
    {
        var roles = await _rolRepository.ObtenerTodos(ct);

        return roles.Select(r => new ObtenerRolesResponse(
            r.Id,
            r.Nombre,
            r.Descripcion,
            r.Activo,
            r.FechaCreacion,
            r.FechaActualizacion)).ToList();
    }
}

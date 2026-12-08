using Application.Abstractions;
using Application.Exceptions;
using Domain.Entities;
using Domain.Exceptions;

namespace Application.Features.Roles.AsignarPermisoRol;

public class AsignarPermisoRolUseCase
{
    private readonly IRolRepository _rolRepository;
    private readonly IPermisoRepository _permisoRepository;
    private readonly IRolPermisoRepository _rolPermisoRepository;
    private readonly IUnitOfWork _unitOfWork;

    public AsignarPermisoRolUseCase(
        IRolRepository rolRepository,
        IPermisoRepository permisoRepository,
        IRolPermisoRepository rolPermisoRepository,
        IUnitOfWork unitOfWork)
    {
        _rolRepository = rolRepository;
        _permisoRepository = permisoRepository;
        _rolPermisoRepository = rolPermisoRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<AsignarPermisoRolResponse> Ejecutar(Guid rolId, AsignarPermisoRolRequest request, CancellationToken ct = default)
    {
        if (rolId == Guid.Empty)
            throw new DomainException("El ID del rol es obligatorio.");

        if (request.PermisoId == Guid.Empty)
            throw new DomainException("El ID del permiso es obligatorio.");

        var rol = await _rolRepository.ObtenerPorId(rolId, ct)
            ?? throw new RolNoEncontradoException(rolId);

        var permiso = await _permisoRepository.ObtenerPorId(request.PermisoId, ct)
            ?? throw new PermisoNoEncontradoException(request.PermisoId);

        if (!permiso.Activo)
            throw new DomainException("No se puede asignar un permiso inactivo.");

        var existente = await _rolPermisoRepository.ObtenerPorIds(rol.Id, permiso.Id, ct);
        if (existente is not null)
        {
            if (existente.Activo)
                throw new AsignacionDuplicadaException("El rol ya tiene asignado ese permiso.");

            existente.Activar();
            _rolPermisoRepository.Actualizar(existente);
            await _unitOfWork.SaveChangesAsync(ct);
            return new AsignarPermisoRolResponse(existente.RolId, existente.PermisoId, existente.Activo, existente.FechaCreacion);
        }

        var nuevo = RolPermiso.Crear(rol.Id, permiso.Id);
        _rolPermisoRepository.Agregar(nuevo);
        await _unitOfWork.SaveChangesAsync(ct);

        return new AsignarPermisoRolResponse(nuevo.RolId, nuevo.PermisoId, nuevo.Activo, nuevo.FechaCreacion);
    }
}

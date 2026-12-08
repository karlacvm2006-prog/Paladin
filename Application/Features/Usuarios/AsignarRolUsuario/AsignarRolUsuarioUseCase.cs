using Application.Abstractions;
using Application.Exceptions;
using Domain.Entities;
using Domain.Exceptions;

namespace Application.Features.Usuarios.AsignarRolUsuario;

public class AsignarRolUsuarioUseCase
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IRolRepository _rolRepository;
    private readonly IUsuarioRolRepository _usuarioRolRepository;
    private readonly IUnitOfWork _unitOfWork;

    public AsignarRolUsuarioUseCase(
        IUsuarioRepository usuarioRepository,
        IRolRepository rolRepository,
        IUsuarioRolRepository usuarioRolRepository,
        IUnitOfWork unitOfWork)
    {
        _usuarioRepository = usuarioRepository;
        _rolRepository = rolRepository;
        _usuarioRolRepository = usuarioRolRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<AsignarRolUsuarioResponse> Ejecutar(Guid usuarioId, AsignarRolUsuarioRequest request, CancellationToken ct = default)
    {
        if (usuarioId == Guid.Empty)
            throw new DomainException("El ID del usuario es obligatorio.");

        if (request.RolId == Guid.Empty)
            throw new DomainException("El ID del rol es obligatorio.");

        var usuario = await _usuarioRepository.ObtenerPorId(usuarioId, ct)
            ?? throw new UsuarioNoEncontradoException(usuarioId);

        var rol = await _rolRepository.ObtenerPorId(request.RolId, ct)
            ?? throw new RolNoEncontradoException(request.RolId);

        if (!rol.Activo)
            throw new DomainException("No se puede asignar un rol inactivo.");

        var existente = await _usuarioRolRepository.ObtenerPorIds(usuario.Id, rol.Id, ct);
        if (existente is not null)
        {
            if (existente.Activo)
                throw new AsignacionDuplicadaException("El usuario ya tiene asignado ese rol.");

            existente.Activar();
            _usuarioRolRepository.Actualizar(existente);
            await _unitOfWork.SaveChangesAsync(ct);
            return new AsignarRolUsuarioResponse(existente.UsuarioId, existente.RolId, existente.Activo, existente.FechaCreacion);
        }

        var nuevo = UsuarioRol.Crear(usuario.Id, rol.Id);
        _usuarioRolRepository.Agregar(nuevo);
        await _unitOfWork.SaveChangesAsync(ct);

        return new AsignarRolUsuarioResponse(nuevo.UsuarioId, nuevo.RolId, nuevo.Activo, nuevo.FechaCreacion);
    }
}

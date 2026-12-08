using Application.Abstractions;
using Application.Exceptions;
using Domain.Entities;
using Domain.Exceptions;

namespace Application.Features.Login.RegistrarUsuario;

public class RegistrarUsuarioUseCase
{
    private const string RolPorDefecto = "PREPARADOR";

    private readonly IPersonalRepository _personalRepository;
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IUsuarioRolRepository _usuarioRolRepository;
    private readonly IRolRepository _rolRepository;
    private readonly IClaveHasher _claveHasher;
    private readonly IUnitOfWork _unitOfWork;

    public RegistrarUsuarioUseCase(
        IPersonalRepository personalRepository,
        IUsuarioRepository usuarioRepository,
        IUsuarioRolRepository usuarioRolRepository,
        IRolRepository rolRepository,
        IClaveHasher claveHasher,
        IUnitOfWork unitOfWork)
    {
        _personalRepository = personalRepository;
        _usuarioRepository = usuarioRepository;
        _usuarioRolRepository = usuarioRolRepository;
        _rolRepository = rolRepository;
        _claveHasher = claveHasher;
        _unitOfWork = unitOfWork;
    }

    public async Task<RegistrarUsuarioResponse> Ejecutar(RegistrarUsuarioRequest request, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Contraseña) || request.Contraseña.Length < 6)
            throw new DomainException("La contraseña debe tener al menos 6 caracteres.");

        var rolDefecto = await _rolRepository.ObtenerPorNombre(RolPorDefecto, ct)
            ?? throw new RolNoEncontradoException(RolPorDefecto);

        if (!rolDefecto.Activo)
            throw new DomainException($"El rol '{RolPorDefecto}' no se encuentra activo.");

        var personal = Personal.Crear(
            request.Cedula,
            request.Nombres,
            request.Apellidos,
            request.Correo,
            request.Telefono,
            request.Direccion);

        var claveHash = _claveHasher.Hash(request.Contraseña);
        var usuario = Usuario.Crear(personal.Id, claveHash);
        var asignacionRol = UsuarioRol.Crear(usuario.Id, rolDefecto.Id);

        _personalRepository.Agregar(personal);
        _usuarioRepository.Agregar(usuario);
        _usuarioRolRepository.Agregar(asignacionRol);
        await _unitOfWork.SaveChangesAsync(ct);

        return new RegistrarUsuarioResponse(
            usuario.Id,
            personal.Id,
            personal.Cedula,
            personal.Correo,
            rolDefecto.Nombre
        );
    }
}

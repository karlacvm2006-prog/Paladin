using Application.Abstractions;
using Application.Exceptions;
using Domain.Entities;
using Domain.Exceptions;

namespace Application.Features.Usuarios.CrearUsuario;

public class CrearUsuarioUseCase
{
    private readonly IPersonalRepository _personalRepository;
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IClaveHasher _claveHasher;
    private readonly IUnitOfWork _unitOfWork;

    public CrearUsuarioUseCase(
        IPersonalRepository personalRepository,
        IUsuarioRepository usuarioRepository,
        IClaveHasher claveHasher,
        IUnitOfWork unitOfWork)
    {
        _personalRepository = personalRepository;
        _usuarioRepository = usuarioRepository;
        _claveHasher = claveHasher;
        _unitOfWork = unitOfWork;
    }

    public async Task<CrearUsuarioResponse> Ejecutar(CrearUsuarioRequest request, CancellationToken ct = default)
    {
        if (request.PersonalId == Guid.Empty)
            throw new DomainException("El ID del personal es obligatorio.");

        if (string.IsNullOrWhiteSpace(request.Contraseña) || request.Contraseña.Length < 8)
            throw new DomainException("La contraseña debe tener al menos 8 caracteres.");

        _ = await _personalRepository.ObtenerPorId(request.PersonalId, ct)
            ?? throw new PersonalNoEncontradoException(request.PersonalId);

        if (await _usuarioRepository.TieneCuenta(request.PersonalId, ct))
            throw new ConflictoException("Esta persona ya tiene una cuenta.");

        var hash = _claveHasher.Hash(request.Contraseña);
        var usuario = Usuario.Crear(request.PersonalId, hash);
        _usuarioRepository.Agregar(usuario);
        await _unitOfWork.SaveChangesAsync(ct);

        return new CrearUsuarioResponse(usuario.Id, usuario.PersonalId, usuario.VersionToken, usuario.Activo, usuario.FechaCreacion);
    }
}

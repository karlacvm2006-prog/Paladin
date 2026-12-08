using Application.Abstractions;
using Application.Exceptions;

namespace Application.Features.Personales.ActualizarPersonal;

public class ActualizarPersonalUseCase
{
    private readonly IPersonalRepository _personalRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ActualizarPersonalUseCase(IPersonalRepository personalRepository, IUnitOfWork unitOfWork)
    {
        _personalRepository = personalRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ActualizarPersonalResponse> Ejecutar(Guid id, ActualizarPersonalRequest request, CancellationToken ct = default)
    {
        var personal = await _personalRepository.ObtenerPorId(id, ct)
            ?? throw new PersonalNoEncontradoException(id);

        personal.Actualizar(
            request.Cedula,
            request.Nombres,
            request.Apellidos,
            request.Correo,
            request.Telefono,
            request.Direccion);

        _personalRepository.Actualizar(personal);
        await _unitOfWork.SaveChangesAsync(ct);

        return new ActualizarPersonalResponse(
            personal.Id,
            personal.Cedula,
            personal.Nombres,
            personal.Apellidos,
            personal.Correo,
            personal.Telefono,
            personal.Direccion,
            personal.Activo,
            personal.FechaCreacion,
            personal.FechaActualizacion);
    }
}

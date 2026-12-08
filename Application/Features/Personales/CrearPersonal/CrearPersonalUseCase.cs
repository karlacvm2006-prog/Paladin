using Application.Abstractions;
using Domain.Entities;

namespace Application.Features.Personales.CrearPersonal;

public class CrearPersonalUseCase
{
    private readonly IPersonalRepository _personalRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CrearPersonalUseCase(IPersonalRepository personalRepository, IUnitOfWork unitOfWork)
    {
        _personalRepository = personalRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<CrearPersonalResponse> Ejecutar(CrearPersonalRequest request, CancellationToken ct = default)
    {
        var personal = Personal.Crear(
            request.Cedula,
            request.Nombres,
            request.Apellidos,
            request.Correo,
            request.Telefono,
            request.Direccion);

        _personalRepository.Agregar(personal);
        await _unitOfWork.SaveChangesAsync(ct);

        return new CrearPersonalResponse(
            personal.Id,
            personal.Cedula,
            personal.Nombres,
            personal.Apellidos,
            personal.Correo,
            personal.Telefono,
            personal.Direccion,
            personal.Activo,
            personal.FechaCreacion);
    }
}

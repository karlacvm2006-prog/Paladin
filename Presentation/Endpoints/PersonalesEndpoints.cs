using Application.Features.Personales.ActivarPersonal;
using Application.Features.Personales.ActualizarPersonal;
using Application.Features.Personales.CrearPersonal;
using Application.Features.Personales.DesactivarPersonal;
using Application.Features.Personales.EliminarPersonal;
using Application.Features.Personales.ObtenerPersonales;
using Application.Features.Personales.ObtenerPersonalPorId;

namespace Presentation.Endpoints;

public static class PersonalesEndpoints
{
    public static IEndpointRouteBuilder MapPersonalesEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/prepapp/personales")
            .RequireAuthorization("personales.gestionar");

        group.MapPost("/", async (CrearPersonalRequest request, CrearPersonalUseCase useCase, CancellationToken ct) =>
        {
            var response = await useCase.Ejecutar(request, ct);
            return Results.Created($"/prepapp/personales/{response.Id}", response);
        });

        group.MapGet("/", async (ObtenerPersonalesUseCase useCase, CancellationToken ct) =>
        {
            var response = await useCase.Ejecutar(ct);
            return Results.Ok(response);
        });

        group.MapGet("/{id:guid}", async (Guid id, ObtenerPersonalPorIdUseCase useCase, CancellationToken ct) =>
        {
            var response = await useCase.Ejecutar(id, ct);
            return Results.Ok(response);
        });

        group.MapPut("/{id:guid}", async (Guid id, ActualizarPersonalRequest request, ActualizarPersonalUseCase useCase, CancellationToken ct) =>
        {
            var response = await useCase.Ejecutar(id, request, ct);
            return Results.Ok(response);
        });

        group.MapPatch("/{id:guid}/activar", async (Guid id, ActivarPersonalUseCase useCase, CancellationToken ct) =>
        {
            await useCase.Ejecutar(id, ct);
            return Results.NoContent();
        });

        group.MapPatch("/{id:guid}/desactivar", async (Guid id, DesactivarPersonalUseCase useCase, CancellationToken ct) =>
        {
            await useCase.Ejecutar(id, ct);
            return Results.NoContent();
        });

        group.MapDelete("/{id:guid}", async (Guid id, EliminarPersonalUseCase useCase, CancellationToken ct) =>
        {
            await useCase.Ejecutar(id, ct);
            return Results.NoContent();
        });

        return app;
    }
}

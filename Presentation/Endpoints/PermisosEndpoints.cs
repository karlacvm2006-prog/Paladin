using Application.Features.Permisos.ActivarPermiso;
using Application.Features.Permisos.ActualizarPermiso;
using Application.Features.Permisos.CrearPermiso;
using Application.Features.Permisos.DesactivarPermiso;
using Application.Features.Permisos.ObtenerPermisoPorId;
using Application.Features.Permisos.ObtenerPermisos;

namespace Presentation.Endpoints;

public static class PermisosEndpoints
{
    public static IEndpointRouteBuilder MapPermisosEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/prepapp/permisos")
            .RequireAuthorization("permisos.gestionar");

        group.MapPost("/", async (CrearPermisoRequest request, CrearPermisoUseCase useCase, CancellationToken ct) =>
        {
            var response = await useCase.Ejecutar(request, ct);
            return Results.Created($"/prepapp/permisos/{response.Id}", response);
        });

        group.MapGet("/", async (ObtenerPermisosUseCase useCase, CancellationToken ct) =>
        {
            var response = await useCase.Ejecutar(ct);
            return Results.Ok(response);
        });

        group.MapGet("/{id:guid}", async (Guid id, ObtenerPermisoPorIdUseCase useCase, CancellationToken ct) =>
        {
            var response = await useCase.Ejecutar(id, ct);
            return Results.Ok(response);
        });

        group.MapPut("/{id:guid}", async (Guid id, ActualizarPermisoRequest request, ActualizarPermisoUseCase useCase, CancellationToken ct) =>
        {
            var response = await useCase.Ejecutar(id, request, ct);
            return Results.Ok(response);
        });

        group.MapPatch("/{id:guid}/activar", async (Guid id, ActivarPermisoUseCase useCase, CancellationToken ct) =>
        {
            await useCase.Ejecutar(id, ct);
            return Results.NoContent();
        });

        group.MapPatch("/{id:guid}/desactivar", async (Guid id, DesactivarPermisoUseCase useCase, CancellationToken ct) =>
        {
            await useCase.Ejecutar(id, ct);
            return Results.NoContent();
        });

        return app;
    }
}

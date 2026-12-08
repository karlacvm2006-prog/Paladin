using Application.Features.Roles.ActivarRol;
using Application.Features.Roles.ActualizarRol;
using Application.Features.Roles.AsignarPermisoRol;
using Application.Features.Roles.CrearRol;
using Application.Features.Roles.DesactivarPermisoRol;
using Application.Features.Roles.DesactivarRol;
using Application.Features.Roles.ObtenerPermisosRol;
using Application.Features.Roles.ObtenerRoles;
using Application.Features.Roles.ObtenerRolPorId;

namespace Presentation.Endpoints;

public static class RolesEndpoints
{
    public static IEndpointRouteBuilder MapRolesEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/prepapp/roles")
            .RequireAuthorization("roles.gestionar");

        group.MapPost("/", async (CrearRolRequest request, CrearRolUseCase useCase, CancellationToken ct) =>
        {
            var response = await useCase.Ejecutar(request, ct);
            return Results.Created($"/prepapp/roles/{response.Id}", response);
        });

        group.MapGet("/", async (ObtenerRolesUseCase useCase, CancellationToken ct) =>
        {
            var response = await useCase.Ejecutar(ct);
            return Results.Ok(response);
        });

        group.MapGet("/{id:guid}", async (Guid id, ObtenerRolPorIdUseCase useCase, CancellationToken ct) =>
        {
            var response = await useCase.Ejecutar(id, ct);
            return Results.Ok(response);
        });

        group.MapPut("/{id:guid}", async (Guid id, ActualizarRolRequest request, ActualizarRolUseCase useCase, CancellationToken ct) =>
        {
            var response = await useCase.Ejecutar(id, request, ct);
            return Results.Ok(response);
        });

        group.MapPatch("/{id:guid}/activar", async (Guid id, ActivarRolUseCase useCase, CancellationToken ct) =>
        {
            await useCase.Ejecutar(id, ct);
            return Results.NoContent();
        });

        group.MapPatch("/{id:guid}/desactivar", async (Guid id, DesactivarRolUseCase useCase, CancellationToken ct) =>
        {
            await useCase.Ejecutar(id, ct);
            return Results.NoContent();
        });

        group.MapGet("/{id:guid}/permisos", async (Guid id, ObtenerPermisosRolUseCase useCase, CancellationToken ct) =>
        {
            var response = await useCase.Ejecutar(id, ct);
            return Results.Ok(response);
        });

        group.MapPost("/{id:guid}/permisos", async (Guid id, AsignarPermisoRolRequest request, AsignarPermisoRolUseCase useCase, CancellationToken ct) =>
        {
            var response = await useCase.Ejecutar(id, request, ct);
            return Results.Created($"/prepapp/roles/{id}/permisos", response);
        });

        group.MapDelete("/{id:guid}/permisos/{permisoId:guid}", async (Guid id, Guid permisoId, DesactivarPermisoRolUseCase useCase, CancellationToken ct) =>
        {
            await useCase.Ejecutar(id, permisoId, ct);
            return Results.NoContent();
        });

        return app;
    }
}

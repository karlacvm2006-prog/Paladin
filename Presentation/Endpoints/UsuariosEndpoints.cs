using Application.Features.Usuarios.ActivarUsuario;
using Application.Features.Usuarios.AsignarRolUsuario;
using Application.Features.Usuarios.CambiarClaveUsuario;
using Application.Features.Usuarios.CrearUsuario;
using Application.Features.Usuarios.DesactivarRolUsuario;
using Application.Features.Usuarios.DesactivarUsuario;
using Application.Features.Usuarios.InvalidarSesionesUsuario;
using Application.Features.Usuarios.ObtenerRolesUsuario;
using Application.Features.Usuarios.ObtenerUsuarioPorId;
using Application.Features.Usuarios.ObtenerUsuarios;
using Application.Features.Usuarios.RehabilitarUsuario;

namespace Presentation.Endpoints;

public static class UsuariosEndpoints
{
    public static IEndpointRouteBuilder MapUsuariosEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/prepapp/usuarios")
            .RequireAuthorization("usuarios.gestionar");

        group.MapPost("/", async (CrearUsuarioRequest request, CrearUsuarioUseCase useCase, CancellationToken ct) =>
        {
            var response = await useCase.Ejecutar(request, ct);
            return Results.Created($"/prepapp/usuarios/{response.Id}", response);
        });

        group.MapGet("/", async (ObtenerUsuariosUseCase useCase, CancellationToken ct) =>
        {
            var response = await useCase.Ejecutar(ct);
            return Results.Ok(response);
        });

        group.MapGet("/{id:guid}", async (Guid id, ObtenerUsuarioPorIdUseCase useCase, CancellationToken ct) =>
        {
            var response = await useCase.Ejecutar(id, ct);
            return Results.Ok(response);
        });

        group.MapPut("/{id:guid}/clave", async (Guid id, CambiarClaveUsuarioRequest request, CambiarClaveUsuarioUseCase useCase, CancellationToken ct) =>
        {
            await useCase.Ejecutar(id, request, ct);
            return Results.NoContent();
        });

        group.MapPatch("/{id:guid}/activar", async (Guid id, ActivarUsuarioUseCase useCase, CancellationToken ct) =>
        {
            await useCase.Ejecutar(id, ct);
            return Results.NoContent();
        });

        group.MapPatch("/{id:guid}/desactivar", async (Guid id, DesactivarUsuarioUseCase useCase, CancellationToken ct) =>
        {
            await useCase.Ejecutar(id, ct);
            return Results.NoContent();
        });

        group.MapPatch("/{id:guid}/rehabilitar", async (Guid id, RehabilitarUsuarioUseCase useCase, CancellationToken ct) =>
        {
            await useCase.Ejecutar(id, ct);
            return Results.NoContent();
        });

        group.MapPost("/{id:guid}/invalidar-sesiones", async (Guid id, InvalidarSesionesUsuarioUseCase useCase, CancellationToken ct) =>
        {
            await useCase.Ejecutar(id, ct);
            return Results.NoContent();
        });

        group.MapGet("/{id:guid}/roles", async (Guid id, ObtenerRolesUsuarioUseCase useCase, CancellationToken ct) =>
        {
            var response = await useCase.Ejecutar(id, ct);
            return Results.Ok(response);
        });

        group.MapPost("/{id:guid}/roles", async (Guid id, AsignarRolUsuarioRequest request, AsignarRolUsuarioUseCase useCase, CancellationToken ct) =>
        {
            var response = await useCase.Ejecutar(id, request, ct);
            return Results.Created($"/prepapp/usuarios/{id}/roles", response);
        });

        group.MapDelete("/{id:guid}/roles/{rolId:guid}", async (Guid id, Guid rolId, DesactivarRolUsuarioUseCase useCase, CancellationToken ct) =>
        {
            await useCase.Ejecutar(id, rolId, ct);
            return Results.NoContent();
        });

        return app;
    }
}

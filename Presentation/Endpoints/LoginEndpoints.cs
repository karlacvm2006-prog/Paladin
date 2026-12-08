using Application.Features.Login.CerrarSesion;
using Application.Features.Login.IniciarSesion;
using Application.Features.Login.RefrescarToken;
using Application.Features.Login.RegistrarUsuario;
using Application.Features.Login.RestablecerContraseña;
using Application.Features.Login.SolicitarRecuperacionContraseña;

namespace Presentation.Endpoints;

public static class LoginEndpoints
{
    public static IEndpointRouteBuilder MapLoginEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/prepapp/login");

        group.MapPost("/registro", async (
            RegistrarUsuarioRequest request,
            RegistrarUsuarioUseCase useCase,
            CancellationToken ct) =>
        {
            var response = await useCase.Ejecutar(request, ct);
            return Results.Created($"/prepapp/usuarios/{response.UsuarioId}", response);
        });

        group.MapPost("/iniciar-sesion", async (
            IniciarSesionRequest request,
            IniciarSesionUseCase useCase,
            CancellationToken ct) =>
        {
            var response = await useCase.Ejecutar(request, ct);
            return Results.Ok(response);
        });

        group.MapPost("/refrescar-token", async (
            RefrescarTokenRequest request,
            RefrescarTokenUseCase useCase,
            CancellationToken ct) =>
        {
            var response = await useCase.Ejecutar(request, ct);
            return Results.Ok(response);
        });

        group.MapPost("/cerrar-sesion", async (
            CerrarSesionRequest request,
            CerrarSesionUseCase useCase,
            CancellationToken ct) =>
        {
            var response = await useCase.Ejecutar(request, ct);
            return Results.Ok(response);
        }).RequireAuthorization();

        group.MapPost("/recuperar-contraseña/solicitar", async (
            SolicitarRecuperacionContraseñaRequest request,
            SolicitarRecuperacionContraseñaUseCase useCase,
            CancellationToken ct) =>
        {
            var response = await useCase.Ejecutar(request, ct);
            return Results.Ok(response);
        });

        group.MapPost("/recuperar-contraseña/restablecer", async (
            RestablecerContraseñaRequest request,
            RestablecerContraseñaUseCase useCase,
            CancellationToken ct) =>
        {
            var response = await useCase.Ejecutar(request, ct);
            return Results.Ok(response);
        });

        return app;
    }
}

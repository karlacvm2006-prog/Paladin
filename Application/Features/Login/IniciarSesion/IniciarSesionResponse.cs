namespace Application.Features.Login.IniciarSesion;

public sealed record IniciarSesionResponse
(
    Guid UsuarioId,
    string Correo,
    string NombreCompleto,
    List<string> Roles,
    List<string> Permisos,
    string AccessToken,
    DateTime ExpiraAccessToken,
    string RefreshToken,
    DateTime ExpiraRefreshToken
);

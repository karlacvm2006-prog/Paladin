namespace Application.Features.Login.RefrescarToken;

public sealed record RefrescarTokenResponse
(
    Guid UsuarioId,
    string AccessToken,
    DateTime ExpiraAccessToken,
    string RefreshToken,
    DateTime ExpiraRefreshToken
);

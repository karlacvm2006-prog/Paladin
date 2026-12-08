namespace Application.Features.Login.RestablecerContraseña;

public sealed record RestablecerContraseñaRequest
(
    string Token,
    string NuevaContraseña
);
namespace Application.Features.Login.SolicitarRecuperacionContraseña;

public sealed record SolicitarRecuperacionContraseñaResponse
(
    string Mensaje,
    string TokenRecuperacion,
    DateTime ExpiraEn
);

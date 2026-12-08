using Domain.Entities;

namespace Application.Abstractions;

public interface IGeneradorTokens
{
    (string Token, DateTime ExpiraEn) GenerarAccessToken(Usuario usuario, List<string> roles, List<string> permisos);
    (string TokenPlano, string TokenHash, DateTime ExpiraEn) GenerarRefreshToken();
    (string TokenPlano, string TokenHash, DateTime ExpiraEn) GenerarTokenRecuperacion();
    string HashearToken(string tokenPlano);
}

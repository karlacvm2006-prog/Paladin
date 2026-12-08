using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Application.Abstractions;
using Domain.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace Infrastructure.Security;

public class GeneradorTokens : IGeneradorTokens
{
    private readonly string _claveSecreta;
    private readonly string _emisor;
    private readonly string _audiencia;

    public GeneradorTokens(IConfiguration configuration)
    {
        _claveSecreta = configuration["Jwt:ClaveSecreta"] ?? configuration["ClaveSecreta"]
            ?? throw new InvalidOperationException("Falta configurar 'Jwt:ClaveSecreta'.");

        if (_claveSecreta.Length < 32)
            throw new InvalidOperationException("'Jwt:ClaveSecreta' debe tener al menos 32 caracteres.");

        _emisor = configuration["Jwt:Emisor"] ?? "PrepappApi";
        _audiencia = configuration["Jwt:Audiencia"] ?? "PrepappClientes";
    }

    public (string Token, DateTime ExpiraEn) GenerarAccessToken(Usuario usuario, List<string> roles, List<string> permisos)
    {
        var expiraEn = DateTime.UtcNow.AddMinutes(60);
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, usuario.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, usuario.Personal.Correo),
            new("version_token", usuario.VersionToken.ToString())
        };

        foreach (var rol in roles)
            claims.Add(new Claim(ClaimTypes.Role, rol));

        foreach (var permiso in permisos)
            claims.Add(new Claim("permiso", permiso));

        var clave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_claveSecreta));
        var credenciales = new SigningCredentials(clave, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _emisor,
            audience: _audiencia,
            claims: claims,
            expires: expiraEn,
            signingCredentials: credenciales);

        var tokenTexto = new JwtSecurityTokenHandler().WriteToken(token);
        return (tokenTexto, expiraEn);
    }

    public (string TokenPlano, string TokenHash, DateTime ExpiraEn) GenerarRefreshToken()
    {
        var tokenPlano = CrearToken();
        return (tokenPlano, HashearToken(tokenPlano), DateTime.UtcNow.AddDays(7));
    }

    public (string TokenPlano, string TokenHash, DateTime ExpiraEn) GenerarTokenRecuperacion()
    {
        var tokenPlano = CrearToken();
        return (tokenPlano, HashearToken(tokenPlano), DateTime.UtcNow.AddMinutes(15));
    }

    public string HashearToken(string tokenPlano)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(tokenPlano.Trim()));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }

    private static string CrearToken()
    {
        var bytes = RandomNumberGenerator.GetBytes(32);
        return Convert.ToBase64String(bytes).Replace('+', '-').Replace('/', '_').TrimEnd('=');
    }
}

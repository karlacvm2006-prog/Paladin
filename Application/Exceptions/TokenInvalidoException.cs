namespace Application.Exceptions;

public class TokenInvalidoException : Exception
{
    public TokenInvalidoException(string mensaje = "El token no es válido o ha expirado.")
        : base(mensaje)
    {
    }
}

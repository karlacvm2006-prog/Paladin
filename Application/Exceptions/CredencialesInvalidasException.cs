namespace Application.Exceptions;

public class CredencialesInvalidasException : Exception
{
    public CredencialesInvalidasException(string mensaje = "Correo o contraseña incorrectos.")
        : base(mensaje)
    {
    }
}
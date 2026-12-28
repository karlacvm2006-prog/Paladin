namespace Application.Exceptions;

public class CredencialesInvalidasException : Exception
{
    public CredencialesInvalidasException(string mensaje = "Correo, cédula o contraseña incorrectos. Después de 5 intentos hay que esperar 15 minutos.")
        : base(mensaje)
    {
    }
}
namespace Application.Exceptions;

public class CuentaInhabilitadaException : Exception
{
    public CuentaInhabilitadaException(string mensaje) : base(mensaje)
    {
    }
}

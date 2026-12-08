namespace Application.Exceptions;

public class AsignacionNoEncontradaException : Exception
{
    public AsignacionNoEncontradaException(string mensaje)
        : base(mensaje)
    {
    }
}

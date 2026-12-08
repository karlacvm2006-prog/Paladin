namespace Application.Exceptions;

public class AsignacionDuplicadaException : Exception
{
    public AsignacionDuplicadaException(string mensaje)
        : base(mensaje)
    {
    }
}

namespace Application.Exceptions;

public sealed class ConflictoException : Exception
{
    public ConflictoException(string mensaje)
        : base(mensaje)
    {
    }
}

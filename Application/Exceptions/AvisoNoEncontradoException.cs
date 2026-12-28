namespace Application.Exceptions;

public sealed class AvisoNoEncontradoException : Exception
{
    public AvisoNoEncontradoException(Guid id)
        : base($"No se encontró el aviso con ID '{id}'.")
    {
    }
}
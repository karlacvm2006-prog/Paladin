namespace Application.Exceptions;

public class RolNoEncontradoException : Exception
{
    public RolNoEncontradoException(Guid id)
        : base($"No se encontró el rol con ID '{id}'.")
    {
    }

    public RolNoEncontradoException(string nombre)
        : base($"No existe el rol '{nombre}' en el sistema.")
    {
    }
}

namespace Application.Exceptions;

public class UsuarioNoEncontradoException : Exception
{
    public UsuarioNoEncontradoException(Guid id)
        : base($"No se encontró el usuario con ID '{id}'.")
    {
    }
}

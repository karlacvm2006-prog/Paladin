namespace Application.Exceptions;

public class PermisoNoEncontradoException : Exception
{
    public PermisoNoEncontradoException(Guid id)
        : base($"No se encontró el permiso con ID '{id}'.")
    {
    }
}

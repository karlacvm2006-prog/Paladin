namespace Application.Exceptions;

public class PersonalNoEncontradoException : Exception
{
    public PersonalNoEncontradoException(Guid id)
        : base($"No se encontró el personal con ID '{id}'.")
    {
    }
}

namespace Application.Exceptions;

public sealed class AccesoAvisoDenegadoException : Exception
{
    public AccesoAvisoDenegadoException(string mensaje = "No tienes acceso a este aviso.")
        : base(mensaje)
    {
    }
}

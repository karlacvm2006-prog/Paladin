namespace Application.Exceptions;

public sealed class DuplicadoException : Exception
{
    public string Campo { get; }
    public string Valor { get; }
    public string Recurso { get; }

    public DuplicadoException(string campo, string valor, string recurso)
        : base(ConstruirMensaje(campo, valor, recurso))
    {
        Campo = campo;
        Valor = valor;
        Recurso = recurso;
    }

    private static string ConstruirMensaje(string campo, string valor, string recurso)
    {
        return string.IsNullOrWhiteSpace(valor)
            ? $"Ya existe un {recurso} con el mismo valor en '{campo}'."
            : $"Ya existe un {recurso} con '{campo}' igual a '{valor}'.";
    }
}

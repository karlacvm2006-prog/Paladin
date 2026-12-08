namespace Application.Abstractions;

public interface IClaveHasher
{
    string Hash(string clave);
    bool Verificar(string clave, string almacenado);
}

using System.Security.Cryptography;
using System.Text;
using Application.Abstractions;
using Konscious.Security.Cryptography;

namespace Infrastructure.Security;

public class ClaveHasher : IClaveHasher
{
    private const int TamanoSal = 16;
    private const int TamanoHash = 32;
    private const int Version = 1;
    private const int IteracionesPorDefecto = 4;
    private const int ParalelismoPorDefecto = 1;
    private const int TamanoMemoriaPorDefecto = 65536;
    private const int TamanoMemoriaMinimo = 19456;

    private readonly int _iteraciones;
    private readonly int _paralelismo;
    private readonly int _tamanoMemoria;

    public ClaveHasher()
        : this(IteracionesPorDefecto, ParalelismoPorDefecto, TamanoMemoriaPorDefecto)
    {
    }

    public ClaveHasher(int iteraciones, int paralelismo, int tamanoMemoria)
    {
        if (iteraciones < 1)
            throw new ArgumentOutOfRangeException(nameof(iteraciones), "Las iteraciones deben ser al menos 1.");

        if (paralelismo < 1)
            throw new ArgumentOutOfRangeException(nameof(paralelismo), "El paralelismo debe ser al menos 1.");

        if (tamanoMemoria < TamanoMemoriaMinimo)
            throw new ArgumentOutOfRangeException(nameof(tamanoMemoria), $"La memoria mínima debe ser de {TamanoMemoriaMinimo} KB.");

        _iteraciones = iteraciones;
        _paralelismo = paralelismo;
        _tamanoMemoria = tamanoMemoria;
    }

    public string Hash(string clave)
    {
        if (string.IsNullOrWhiteSpace(clave))
            throw new ArgumentException("La clave es obligatoria.", nameof(clave));

        var sal = RandomNumberGenerator.GetBytes(TamanoSal);
        var hash = HashClave(clave, sal, _iteraciones, _paralelismo, _tamanoMemoria);

        return string.Join(
            '.',
            Version,
            _iteraciones,
            _paralelismo,
            _tamanoMemoria,
            Convert.ToBase64String(sal),
            Convert.ToBase64String(hash));
    }

    public bool Verificar(string clave, string almacenado)
    {
        if (string.IsNullOrWhiteSpace(clave) || string.IsNullOrWhiteSpace(almacenado))
            return false;

        var partes = almacenado.Split('.');
        if (partes.Length != 6)
            return false;

        if (!int.TryParse(partes[0], out var version) || version != Version)
            return false;

        if (!int.TryParse(partes[1], out var iteraciones) || iteraciones < 1)
            return false;

        if (!int.TryParse(partes[2], out var paralelismo) || paralelismo < 1)
            return false;

        if (!int.TryParse(partes[3], out var tamanoMemoria) || tamanoMemoria < TamanoMemoriaMinimo)
            return false;

        try
        {
            var sal = Convert.FromBase64String(partes[4]);
            var esperado = Convert.FromBase64String(partes[5]);
            var calculado = HashClave(clave, sal, iteraciones, paralelismo, tamanoMemoria);

            return CryptographicOperations.FixedTimeEquals(calculado, esperado);
        }
        catch (FormatException)
        {
            return false;
        }
    }

    private static byte[] HashClave(string clave, byte[] sal, int iteraciones, int paralelismo, int tamanoMemoria)
    {
        using var argon2 = new Argon2id(Encoding.UTF8.GetBytes(clave))
        {
            Salt = sal,
            Iterations = iteraciones,
            DegreeOfParallelism = paralelismo,
            MemorySize = tamanoMemoria
        };

        return argon2.GetBytes(TamanoHash);
    }
}

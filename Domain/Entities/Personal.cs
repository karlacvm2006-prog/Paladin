using System.Net.Mail;
using System.Text.RegularExpressions;
using Domain.Exceptions;

namespace Domain.Entities;

public sealed class Personal
{
    public const int LongitudMaximaCedula = 20;
    public const int LongitudMaximaNombres = 150;
    public const int LongitudMaximaApellidos = 150;
    public const int LongitudMaximaCorreo = 256;
    public const int LongitudMaximaTelefono = 30;
    public const int LongitudMaximaDireccion = 300;

    private readonly List<Usuario> _usuarios = new();

    public Guid Id { get; private set; }
    public string Cedula { get; private set; } = string.Empty;
    public string Nombres { get; private set; } = string.Empty;
    public string Apellidos { get; private set; } = string.Empty;
    public string Correo { get; private set; } = string.Empty;
    public string? Telefono { get; private set; }
    public string? Direccion { get; private set; }
    public bool Activo { get; private set; }
    public DateTime FechaCreacion { get; private set; }
    public DateTime? FechaActualizacion { get; private set; }

    public IReadOnlyCollection<Usuario> Usuarios => _usuarios;

    private Personal() { }

    public static string NormalizarCorreo(string correo)
    {
        if (string.IsNullOrWhiteSpace(correo))
            throw new DomainException("El correo es obligatorio.");

        var correoLimpio = correo.Trim().ToLowerInvariant();
        if (correoLimpio.Length > LongitudMaximaCorreo)
            throw new DomainException("El correo no es válido.");

        try
        {
            var direccionCorreo = new MailAddress(correoLimpio);
            if (!string.Equals(direccionCorreo.Address, correoLimpio, StringComparison.Ordinal))
                throw new DomainException("El correo no es válido.");

            var host = direccionCorreo.Host;
            var ultimoPunto = host.LastIndexOf('.');
            if (ultimoPunto <= 0 || ultimoPunto >= host.Length - 2 || host.Contains(".."))
                throw new DomainException("El correo no es válido.");
        }
        catch (FormatException)
        {
            throw new DomainException("El correo no es válido.");
        }

        return correoLimpio;
    }

    public static string NormalizarCedula(string cedula)
    {
        if (string.IsNullOrWhiteSpace(cedula))
            throw new DomainException("La cédula es obligatoria.");

        var limpia = cedula.ToUpperInvariant().Replace(".", "").Replace("-", "").Replace(" ", "");
        var partes = Regex.Match(limpia, "^([VE]?)0*([1-9][0-9]{6,7})$");
        if (!partes.Success)
            throw new DomainException("La cédula debe tener 7 u 8 números. Por ejemplo: V-12345678.");

        var tipo = partes.Groups[1].Length == 0 ? "V" : partes.Groups[1].Value;
        return $"{tipo}-{partes.Groups[2].Value}";
    }

    public static Personal Crear(
        string cedula,
        string nombres,
        string apellidos,
        string correo,
        string? telefono,
        string? direccion)
    {
        Validar(nombres, apellidos, correo, telefono, direccion);

        var cedulaLimpia = NormalizarCedula(cedula);
        var nombresLimpios = nombres.Trim();
        var apellidosLimpios = apellidos.Trim();
        var correoLimpio = correo.Trim();

        return new Personal
        {
            Id = Guid.CreateVersion7(),
            Cedula = cedulaLimpia,
            Nombres = nombresLimpios,
            Apellidos = apellidosLimpios,
            Correo = correoLimpio.ToLowerInvariant(),
            Telefono = string.IsNullOrWhiteSpace(telefono) ? null : telefono.Trim(),
            Direccion = string.IsNullOrWhiteSpace(direccion) ? null : direccion.Trim(),
            Activo = true,
            FechaCreacion = DateTime.UtcNow
        };
    }

    public void Actualizar(
        string cedula,
        string nombres,
        string apellidos,
        string correo,
        string? telefono,
        string? direccion)
    {
        Validar(nombres, apellidos, correo, telefono, direccion);

        var correoLimpio = correo.Trim();

        Cedula = NormalizarCedula(cedula);
        Nombres = nombres.Trim();
        Apellidos = apellidos.Trim();
        Correo = correoLimpio.ToLowerInvariant();
        Telefono = string.IsNullOrWhiteSpace(telefono) ? null : telefono.Trim();
        Direccion = string.IsNullOrWhiteSpace(direccion) ? null : direccion.Trim();
        FechaActualizacion = DateTime.UtcNow;
    }

    public void Activar()
    {
        if (Activo)
            return;

        Activo = true;
        FechaActualizacion = DateTime.UtcNow;
    }

    public void Desactivar()
    {
        if (!Activo)
            return;

        Activo = false;
        FechaActualizacion = DateTime.UtcNow;
    }

    public void AgregarUsuario(Usuario usuario)
    {
        if (usuario is null)
            throw new DomainException("El usuario es obligatorio.");

        if (usuario.PersonalId != Id)
            throw new DomainException("El usuario no pertenece al personal.");

        _usuarios.Add(usuario);
    }

    private static void Validar(
        string nombres,
        string apellidos,
        string correo,
        string? telefono,
        string? direccion)
    {
        if (string.IsNullOrWhiteSpace(nombres))
            throw new DomainException("Los nombres son obligatorios.");

        if (nombres.Trim().Length > LongitudMaximaNombres)
            throw new DomainException($"Los nombres no pueden superar {LongitudMaximaNombres} caracteres.");

        if (string.IsNullOrWhiteSpace(apellidos))
            throw new DomainException("Los apellidos son obligatorios.");

        if (apellidos.Trim().Length > LongitudMaximaApellidos)
            throw new DomainException($"Los apellidos no pueden superar {LongitudMaximaApellidos} caracteres.");

        NormalizarCorreo(correo);

        if (!string.IsNullOrWhiteSpace(telefono) && telefono.Trim().Length > LongitudMaximaTelefono)
            throw new DomainException($"El teléfono no puede superar {LongitudMaximaTelefono} caracteres.");

        if (!string.IsNullOrWhiteSpace(direccion) && direccion.Trim().Length > LongitudMaximaDireccion)
            throw new DomainException($"La dirección no puede superar {LongitudMaximaDireccion} caracteres.");
    }
}
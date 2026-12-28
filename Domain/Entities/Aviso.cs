using Domain.Exceptions;

namespace Domain.Entities;

public sealed class Aviso
{
    public const int LongitudMaximaTitulo = 150;
    public const int LongitudMaximaContenido = 2000;

    private readonly List<LecturaAviso> _lecturas = new();

    public Guid Id { get; private set; }
    public Guid AutorUsuarioId { get; private set; }
    public Usuario AutorUsuario { get; private set; } = null!;
    public Guid? DestinatarioUsuarioId { get; private set; }
    public Usuario? DestinatarioUsuario { get; private set; }
    public string Titulo { get; private set; } = string.Empty;
    public string Contenido { get; private set; } = string.Empty;
    public bool EsGlobal { get; private set; }
    public bool Activo { get; private set; }
    public DateTime FechaCreacion { get; private set; }
    public DateTime? FechaActualizacion { get; private set; }

    public IReadOnlyCollection<LecturaAviso> Lecturas => _lecturas;

    private Aviso() { }

    public static Aviso CrearGlobal(Guid autorUsuarioId, string titulo, string contenido)
    {
        var (tituloLimpio, contenidoLimpio) = Validar(autorUsuarioId, titulo, contenido);

        return new Aviso
        {
            Id = Guid.CreateVersion7(),
            AutorUsuarioId = autorUsuarioId,
            DestinatarioUsuarioId = null,
            Titulo = tituloLimpio,
            Contenido = contenidoLimpio,
            EsGlobal = true,
            Activo = true,
            FechaCreacion = DateTime.UtcNow
        };
    }

    public static Aviso CrearDirecto(Guid autorUsuarioId, Guid destinatarioUsuarioId, string titulo, string contenido)
    {
        if (destinatarioUsuarioId == Guid.Empty)
            throw new DomainException("El destinatario es obligatorio para un aviso directo.");

        if (destinatarioUsuarioId == autorUsuarioId)
            throw new DomainException("No puedes enviarte un aviso directo a ti mismo.");

        var (tituloLimpio, contenidoLimpio) = Validar(autorUsuarioId, titulo, contenido);

        return new Aviso
        {
            Id = Guid.CreateVersion7(),
            AutorUsuarioId = autorUsuarioId,
            DestinatarioUsuarioId = destinatarioUsuarioId,
            Titulo = tituloLimpio,
            Contenido = contenidoLimpio,
            EsGlobal = false,
            Activo = true,
            FechaCreacion = DateTime.UtcNow
        };
    }

    public void Actualizar(string titulo, string contenido)
    {
        var (tituloLimpio, contenidoLimpio) = Validar(AutorUsuarioId, titulo, contenido);

        Titulo = tituloLimpio;
        Contenido = contenidoLimpio;
        FechaActualizacion = DateTime.UtcNow;
    }

    public void Desactivar()
    {
        if (!Activo)
            return;

        Activo = false;
        FechaActualizacion = DateTime.UtcNow;
    }

    public void RegistrarLectura(LecturaAviso lectura)
    {
        if (lectura is null)
            throw new DomainException("La lectura es obligatoria.");

        if (lectura.AvisoId != Id)
            throw new DomainException("La lectura no pertenece al aviso.");

        if (_lecturas.Any(l => l.UsuarioId == lectura.UsuarioId))
            return;

        _lecturas.Add(lectura);
    }

    private static (string Titulo, string Contenido) Validar(Guid autorUsuarioId, string titulo, string contenido)
    {
        if (autorUsuarioId == Guid.Empty)
            throw new DomainException("El autor del aviso es obligatorio.");

        if (string.IsNullOrWhiteSpace(titulo))
            throw new DomainException("El título es obligatorio.");

        var tituloLimpio = titulo.Trim();
        if (tituloLimpio.Length > LongitudMaximaTitulo)
            throw new DomainException($"El título no debe exceder {LongitudMaximaTitulo} caracteres.");

        if (string.IsNullOrWhiteSpace(contenido))
            throw new DomainException("El contenido es obligatorio.");

        var contenidoLimpio = contenido.Trim();
        if (contenidoLimpio.Length > LongitudMaximaContenido)
            throw new DomainException($"El contenido no debe exceder {LongitudMaximaContenido} caracteres.");

        return (tituloLimpio, contenidoLimpio);
    }
}

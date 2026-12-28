using Domain.Exceptions;

namespace Domain.Entities;

public sealed class LecturaAviso
{
    public Guid AvisoId { get; private set; }
    public Aviso Aviso { get; private set; } = null!;
    public Guid UsuarioId { get; private set; }
    public Usuario Usuario { get; private set; } = null!;
    public DateTime FechaLectura { get; private set; }

    private LecturaAviso() { }

    public static LecturaAviso Crear(Guid avisoId, Guid usuarioId, DateTime ahora)
    {
        if (avisoId == Guid.Empty)
            throw new DomainException("El aviso es obligatorio.");

        if (usuarioId == Guid.Empty)
            throw new DomainException("El usuario es obligatorio.");

        return new LecturaAviso
        {
            AvisoId = avisoId,
            UsuarioId = usuarioId,
            FechaLectura = ahora
        };
    }

    public void AsignarAviso(Aviso aviso)
    {
        if (aviso is null)
            throw new DomainException("El aviso es obligatorio.");

        if (aviso.Id != AvisoId)
            throw new DomainException("El aviso no coincide con la lectura.");

        Aviso = aviso;
    }

    public void AsignarUsuario(Usuario usuario)
    {
        if (usuario is null)
            throw new DomainException("El usuario es obligatorio.");

        if (usuario.Id != UsuarioId)
            throw new DomainException("El usuario no coincide con la lectura.");

        Usuario = usuario;
    }
}

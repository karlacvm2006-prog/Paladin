using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class AvisoConfiguration : IEntityTypeConfiguration<Aviso>
{
    public void Configure(EntityTypeBuilder<Aviso> builder)
    {
        builder.ToTable("avisos");
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Id).ValueGeneratedNever();

        builder.Property(a => a.AutorUsuarioId)
            .IsRequired();

        builder.Property(a => a.DestinatarioUsuarioId);

        builder.Property(a => a.Titulo)
            .IsRequired()
            .HasMaxLength(Aviso.LongitudMaximaTitulo);

        builder.Property(a => a.Contenido)
            .IsRequired()
            .HasMaxLength(Aviso.LongitudMaximaContenido);

        builder.Property(a => a.EsGlobal)
            .IsRequired();

        builder.Property(a => a.Activo)
            .IsRequired();

        builder.Property(a => a.FechaCreacion)
            .IsRequired();

        builder.Property(a => a.FechaActualizacion);

        builder.HasOne(a => a.AutorUsuario)
            .WithMany()
            .HasForeignKey(a => a.AutorUsuarioId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(a => a.DestinatarioUsuario)
            .WithMany()
            .HasForeignKey(a => a.DestinatarioUsuarioId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(a => a.Lecturas)
            .WithOne(l => l.Aviso)
            .HasForeignKey(l => l.AvisoId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(a => new { a.EsGlobal, a.Activo, a.FechaCreacion });
        builder.HasIndex(a => new { a.DestinatarioUsuarioId, a.Activo, a.FechaCreacion });
    }
}

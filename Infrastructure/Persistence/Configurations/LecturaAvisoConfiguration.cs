using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class LecturaAvisoConfiguration : IEntityTypeConfiguration<LecturaAviso>
{
    public void Configure(EntityTypeBuilder<LecturaAviso> builder)
    {
        builder.ToTable("lecturas_avisos");
        builder.HasKey(l => new { l.AvisoId, l.UsuarioId });

        builder.Property(l => l.FechaLectura)
            .IsRequired();

        builder.HasOne(l => l.Usuario)
            .WithMany()
            .HasForeignKey(l => l.UsuarioId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

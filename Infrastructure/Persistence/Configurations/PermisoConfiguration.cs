using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class PermisoConfiguration : IEntityTypeConfiguration<Permiso>
{
    public void Configure(EntityTypeBuilder<Permiso> builder)
    {
        builder.ToTable("permisos");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).ValueGeneratedNever();

        builder.Property(p => p.Etiqueta)
            .IsRequired()
            .HasMaxLength(Permiso.LongitudMaximaEtiqueta);

        builder.Property(p => p.Codigo)
            .IsRequired()
            .HasMaxLength(Permiso.LongitudMaximaCodigo);

        builder.HasIndex(p => p.Codigo).IsUnique();

        builder.Property(p => p.Descripcion)
            .HasMaxLength(Permiso.LongitudMaximaDescripcion);

        builder.Property(p => p.Activo)
            .IsRequired();

        builder.Property(p => p.FechaCreacion)
            .IsRequired();

        builder.Property(p => p.FechaActualizacion);

        builder.HasMany(p => p.RolesPermisos)
            .WithOne(rp => rp.Permiso)
            .HasForeignKey(rp => rp.PermisoId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
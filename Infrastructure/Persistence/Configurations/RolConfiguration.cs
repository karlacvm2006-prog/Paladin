using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class RolConfiguration : IEntityTypeConfiguration<Rol>
{
    public void Configure(EntityTypeBuilder<Rol> builder)
    {
        builder.ToTable("roles");
        builder.HasKey(r => r.Id);
        builder.Property(r => r.Id).ValueGeneratedNever();

        builder.Property(r => r.Nombre)
            .IsRequired()
            .HasMaxLength(Rol.LongitudMaximaNombre);

        builder.HasIndex(r => r.Nombre).IsUnique();

        builder.Property(r => r.Descripcion)
            .HasMaxLength(Rol.LongitudMaximaDescripcion);

        builder.Property(r => r.Activo)
            .IsRequired();

        builder.Property(r => r.FechaCreacion)
            .IsRequired();

        builder.Property(r => r.FechaActualizacion);

        builder.HasMany(r => r.UsuariosRoles)
            .WithOne(ur => ur.Rol)
            .HasForeignKey(ur => ur.RolId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(r => r.PermisosRoles)
            .WithOne(rp => rp.Rol)
            .HasForeignKey(rp => rp.RolId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
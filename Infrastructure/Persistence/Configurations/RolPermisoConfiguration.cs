using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class RolPermisoConfiguration : IEntityTypeConfiguration<RolPermiso>
{
    public void Configure(EntityTypeBuilder<RolPermiso> builder)
    {
        builder.ToTable("roles_permisos");
        builder.HasKey(rp => new { rp.RolId, rp.PermisoId });

        builder.Property(rp => rp.Activo)
            .IsRequired();

        builder.Property(rp => rp.FechaCreacion)
            .IsRequired();

        builder.Property(rp => rp.FechaActualizacion);
    }
}
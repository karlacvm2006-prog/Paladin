using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class UsuarioRolConfiguration : IEntityTypeConfiguration<UsuarioRol>
{
    public void Configure(EntityTypeBuilder<UsuarioRol> builder)
    {
        builder.ToTable("usuarios_roles");
        builder.HasKey(ur => new { ur.UsuarioId, ur.RolId });

        builder.Property(ur => ur.Activo)
            .IsRequired();

        builder.Property(ur => ur.FechaCreacion)
            .IsRequired();

        builder.Property(ur => ur.FechaActualizacion);
    }
}
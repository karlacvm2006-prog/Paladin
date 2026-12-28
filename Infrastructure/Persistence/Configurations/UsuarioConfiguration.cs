using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.ToTable("usuarios");
        builder.HasKey(u => u.Id);
        builder.Property(u => u.Id).ValueGeneratedNever();

        builder.Property(u => u.PersonalId)
            .IsRequired();

        builder.Property(u => u.ClaveHash)
            .IsRequired()
            .HasMaxLength(Usuario.LongitudMaximaClaveHash);

        builder.Property(u => u.VersionToken)
            .IsRequired();

        builder.Property(u => u.IntentosFallidos)
            .IsRequired()
            .IsConcurrencyToken();

        builder.Property(u => u.BloqueadoHasta);

        builder.Property(u => u.UltimoAcceso);

        builder.Property(u => u.InhabilitadoPorFaltas)
            .IsRequired();

        builder.Property(u => u.Activo)
            .IsRequired();

        builder.Property(u => u.FechaCreacion)
            .IsRequired();

        builder.Property(u => u.FechaActualizacion);

        builder.HasMany(u => u.Roles)
            .WithOne(ur => ur.Usuario)
            .HasForeignKey(ur => ur.UsuarioId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(u => u.RefreshTokens)
            .WithOne(rt => rt.Usuario)
            .HasForeignKey(rt => rt.UsuarioId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(u => u.TokensRecuperacion)
            .WithOne(tr => tr.Usuario)
            .HasForeignKey(tr => tr.UsuarioId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
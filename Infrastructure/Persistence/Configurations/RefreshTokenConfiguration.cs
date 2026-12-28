using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        builder.ToTable("refresh_tokens");
        builder.HasKey(rt => rt.Id);
        builder.Property(rt => rt.Id).ValueGeneratedNever();

        builder.Property(rt => rt.UsuarioId)
            .IsRequired();

        builder.Property(rt => rt.TokenHash)
            .IsRequired()
            .HasMaxLength(RefreshToken.LongitudTokenHash);

        builder.HasIndex(rt => rt.TokenHash).IsUnique();

        builder.Property(rt => rt.ExpiraEn)
            .IsRequired();

        builder.Property(rt => rt.CreadoEn)
            .IsRequired();

        builder.Property(rt => rt.RevocadoEn)
            .IsConcurrencyToken();

        builder.Property(rt => rt.ReemplazadoPorHash)
            .HasMaxLength(RefreshToken.LongitudTokenHash)
            .IsConcurrencyToken();
    }
}
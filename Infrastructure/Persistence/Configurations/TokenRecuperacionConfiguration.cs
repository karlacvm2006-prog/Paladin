using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class TokenRecuperacionConfiguration : IEntityTypeConfiguration<TokenRecuperacion>
{
    public void Configure(EntityTypeBuilder<TokenRecuperacion> builder)
    {
        builder.ToTable("tokens_recuperacion");
        builder.HasKey(tr => tr.Id);
        builder.Property(tr => tr.Id).ValueGeneratedNever();

        builder.Property(tr => tr.UsuarioId)
            .IsRequired();

        builder.Property(tr => tr.TokenHash)
            .IsRequired()
            .HasMaxLength(TokenRecuperacion.LongitudTokenHash);

        builder.HasIndex(tr => tr.TokenHash).IsUnique();

        builder.Property(tr => tr.ExpiraEn)
            .IsRequired();

        builder.Property(tr => tr.CreadoEn)
            .IsRequired();

        builder.Property(tr => tr.UsadoEn);
    }
}

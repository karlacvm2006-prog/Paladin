using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class PersonalConfiguration : IEntityTypeConfiguration<Personal>
{
    public void Configure(EntityTypeBuilder<Personal> builder)
    {
        builder.ToTable("personal");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).ValueGeneratedNever();

        builder.Property(p => p.Cedula)
            .IsRequired()
            .HasMaxLength(Personal.LongitudMaximaCedula);

        builder.HasIndex(p => p.Cedula).IsUnique();

        builder.Property(p => p.Nombres)
            .IsRequired()
            .HasMaxLength(Personal.LongitudMaximaNombres);

        builder.Property(p => p.Apellidos)
            .IsRequired()
            .HasMaxLength(Personal.LongitudMaximaApellidos);

        builder.Property(p => p.Correo)
            .IsRequired()
            .HasMaxLength(Personal.LongitudMaximaCorreo);

        builder.HasIndex(p => p.Correo).IsUnique();

        builder.Property(p => p.Telefono)
            .HasMaxLength(Personal.LongitudMaximaTelefono);

        builder.Property(p => p.Direccion)
            .HasMaxLength(Personal.LongitudMaximaDireccion);

        builder.Property(p => p.Activo)
            .IsRequired();

        builder.Property(p => p.FechaCreacion)
            .IsRequired();

        builder.Property(p => p.FechaActualizacion);

        builder.HasMany(p => p.Usuarios)
            .WithOne(u => u.Personal)
            .HasForeignKey(u => u.PersonalId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
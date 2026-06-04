using CreditoAmbar.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CreditoAmbar.Infrastructure.Persistence.Configurations;

public class EmpleadoConfiguration : IEntityTypeConfiguration<Empleado>
{
    public void Configure(EntityTypeBuilder<Empleado> b)
    {
        b.ToTable("empleado");
        b.HasKey(e => e.Id);
        b.Property(e => e.Id).HasColumnName("id");
        b.Property(e => e.Nombre).HasColumnName("nombre").HasMaxLength(80).IsRequired();
        b.Property(e => e.ApellidoPaterno).HasColumnName("apellido_paterno").HasMaxLength(60).IsRequired();
        b.Property(e => e.ApellidoMaterno).HasColumnName("apellido_materno").HasMaxLength(60);
        b.Property(e => e.Email).HasColumnName("email").HasMaxLength(150).IsRequired();
        b.Property(e => e.PasswordHash).HasColumnName("password_hash").IsRequired();
        b.Property(e => e.Telefono).HasColumnName("telefono").HasMaxLength(15);
        b.Property(e => e.Cargo).HasColumnName("cargo").HasMaxLength(80).HasDefaultValue("Agente");
        b.Property(e => e.FotoUrl).HasColumnName("foto_url");
        b.Property(e => e.Activo).HasColumnName("activo").HasDefaultValue(true);
        b.Property(e => e.CreatedAt).HasColumnName("created_at");
        b.Property(e => e.UpdatedAt).HasColumnName("updated_at");
        b.HasIndex(e => e.Email).IsUnique();
    }
}
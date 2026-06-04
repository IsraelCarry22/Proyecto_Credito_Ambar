using CreditoAmbar.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CreditoAmbar.Infrastructure.Persistence.Configurations;

public class AvalConfiguration : IEntityTypeConfiguration<Aval>
{
    public void Configure(EntityTypeBuilder<Aval> b)
    {
        b.ToTable("aval");
        b.HasKey(e => e.Id);
        b.Property(e => e.Id).HasColumnName("id");
        b.Property(e => e.ClienteId).HasColumnName("cliente_id").IsRequired();
        b.Property(e => e.Nombre).HasColumnName("nombre").HasMaxLength(80).IsRequired();
        b.Property(e => e.ApellidoPaterno).HasColumnName("apellido_paterno").HasMaxLength(60).IsRequired();
        b.Property(e => e.ApellidoMaterno).HasColumnName("apellido_materno").HasMaxLength(60);
        b.Property(e => e.Curp).HasColumnName("curp").HasMaxLength(18);
        b.Property(e => e.TelefonoCelular).HasColumnName("telefono_celular").HasMaxLength(15).IsRequired();
        b.Property(e => e.TelefonoAdicional).HasColumnName("telefono_adicional").HasMaxLength(15);
        b.Property(e => e.Direccion).HasColumnName("direccion").IsRequired();
        b.Property(e => e.FotoUrl).HasColumnName("foto_url");
        b.Property(e => e.Activo).HasColumnName("activo").HasDefaultValue(true);
        b.Property(e => e.CreatedAt).HasColumnName("created_at");
        b.Property(e => e.UpdatedAt).HasColumnName("updated_at");

        b.HasOne(e => e.Cliente)
         .WithMany(c => c.Avales)
         .HasForeignKey(e => e.ClienteId)
         .OnDelete(DeleteBehavior.Cascade);
    }
}
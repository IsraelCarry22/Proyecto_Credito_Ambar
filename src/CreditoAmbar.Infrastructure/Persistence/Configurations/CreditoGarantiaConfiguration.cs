using CreditoAmbar.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CreditoAmbar.Infrastructure.Persistence.Configurations;

public class CreditoGarantiaConfiguration : IEntityTypeConfiguration<CreditoGarantia>
{
    public void Configure(EntityTypeBuilder<CreditoGarantia> b)
    {
        b.ToTable("credito_garantia");
        b.HasKey(e => e.Id);
        b.Property(e => e.Id).HasColumnName("id");
        b.Property(e => e.CreditoId).HasColumnName("credito_id").IsRequired();
        b.Property(e => e.GarantiaId).HasColumnName("garantia_id").IsRequired();
        b.Property(e => e.Estado).HasColumnName("estado");
        b.Property(e => e.FechaVinculacion).HasColumnName("fecha_vinculacion");
        b.Property(e => e.FechaEntrega).HasColumnName("fecha_entrega");
        b.Property(e => e.FechaDevolucion).HasColumnName("fecha_devolucion");
        b.Property(e => e.Observaciones).HasColumnName("observaciones");

        b.HasIndex(e => new { e.CreditoId, e.GarantiaId }).IsUnique();

        b.HasOne(e => e.Credito)
         .WithMany(c => c.CreditoGarantias)
         .HasForeignKey(e => e.CreditoId)
         .OnDelete(DeleteBehavior.Cascade);

        b.HasOne(e => e.Garantia)
         .WithMany(g => g.CreditoGarantias)
         .HasForeignKey(e => e.GarantiaId)
         .OnDelete(DeleteBehavior.Restrict);
    }
}
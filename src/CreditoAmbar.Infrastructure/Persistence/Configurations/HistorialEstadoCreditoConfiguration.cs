using CreditoAmbar.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CreditoAmbar.Infrastructure.Persistence.Configurations;

public class HistorialEstadoCreditoConfiguration : IEntityTypeConfiguration<HistorialEstadoCredito>
{
    public void Configure(EntityTypeBuilder<HistorialEstadoCredito> b)
    {
        b.ToTable("historial_estado_credito");
        b.HasKey(e => e.Id);
        b.Property(e => e.Id).HasColumnName("id");
        b.Property(e => e.CreditoId).HasColumnName("credito_id").IsRequired();
        b.Property(e => e.EstadoAnterior).HasColumnName("estado_anterior");
        b.Property(e => e.EstadoNuevo).HasColumnName("estado_nuevo").IsRequired();
        b.Property(e => e.Motivo).HasColumnName("motivo");
        b.Property(e => e.EmpleadoId).HasColumnName("empleado_id");
        b.Property(e => e.CreatedAt).HasColumnName("created_at");

        b.HasOne(e => e.Credito)
         .WithMany(c => c.Historial)
         .HasForeignKey(e => e.CreditoId)
         .OnDelete(DeleteBehavior.Cascade);

        b.HasOne(e => e.Empleado)
         .WithMany()
         .HasForeignKey(e => e.EmpleadoId)
         .OnDelete(DeleteBehavior.Restrict);
    }
}
using CreditoAmbar.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CreditoAmbar.Infrastructure.Persistence.Configurations;

public class PagoProgramadoConfiguration : IEntityTypeConfiguration<PagoProgramado>
{
    public void Configure(EntityTypeBuilder<PagoProgramado> b)
    {
        b.ToTable("pago_programado");
        b.HasKey(e => e.Id);
        b.Property(e => e.Id).HasColumnName("id");
        b.Property(e => e.CreditoId).HasColumnName("credito_id").IsRequired();
        b.Property(e => e.NumeroSemana).HasColumnName("numero_semana").IsRequired();
        b.Property(e => e.FechaLimite).HasColumnName("fecha_limite").IsRequired();
        b.Property(e => e.MontoBase).HasColumnName("monto_base").HasPrecision(10, 2).IsRequired();
        b.Property(e => e.MultaAplicada).HasColumnName("multa_aplicada").HasPrecision(10, 2).HasDefaultValue(0m);
        b.Property(e => e.TotalAPagar).HasColumnName("total_a_pagar")
         .HasPrecision(10, 2)
         .ValueGeneratedOnAddOrUpdate();  // columna generada en BD
        b.Property(e => e.Tipo).HasColumnName("tipo");
        b.Property(e => e.Estado).HasColumnName("estado");
        b.Property(e => e.CreatedAt).HasColumnName("created_at");
        b.Property(e => e.UpdatedAt).HasColumnName("updated_at");

        b.HasIndex(e => new { e.CreditoId, e.NumeroSemana }).IsUnique();
        b.HasIndex(e => e.FechaLimite);
        b.HasIndex(e => e.Estado);

        b.HasOne(e => e.Credito)
         .WithMany(c => c.PagosProgramados)
         .HasForeignKey(e => e.CreditoId)
         .OnDelete(DeleteBehavior.Cascade);
    }
}
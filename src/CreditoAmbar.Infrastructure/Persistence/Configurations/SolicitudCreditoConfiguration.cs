using CreditoAmbar.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CreditoAmbar.Infrastructure.Persistence.Configurations;

public class SolicitudCreditoConfiguration : IEntityTypeConfiguration<SolicitudCredito>
{
    public void Configure(EntityTypeBuilder<SolicitudCredito> b)
    {
        b.ToTable("solicitud_credito");
        b.HasKey(e => e.Id);
        b.Property(e => e.Id).HasColumnName("id");
        b.Property(e => e.ClienteId).HasColumnName("cliente_id").IsRequired();
        b.Property(e => e.EmpleadoId).HasColumnName("empleado_id").IsRequired();
        b.Property(e => e.GarantiaId).HasColumnName("garantia_id").IsRequired();
        b.Property(e => e.AvalId).HasColumnName("aval_id").IsRequired();
        b.Property(e => e.MontoSolicitado).HasColumnName("monto_solicitado").HasPrecision(10, 2).IsRequired();
        b.Property(e => e.PlazoSemanas).HasColumnName("plazo_semanas").IsRequired();
        b.Property(e => e.Estado).HasColumnName("estado");
        b.Property(e => e.MontoAprobado).HasColumnName("monto_aprobado").HasPrecision(10, 2);
        b.Property(e => e.MotivoRechazo).HasColumnName("motivo_rechazo");
        b.Property(e => e.EmpleadoResolucionId).HasColumnName("empleado_resolucion_id");
        b.Property(e => e.FechaSolicitud).HasColumnName("fecha_solicitud");
        b.Property(e => e.FechaResolucion).HasColumnName("fecha_resolucion");
        b.Property(e => e.IdempotencyKey).HasColumnName("idempotency_key").HasMaxLength(64).IsRequired();
        b.Property(e => e.CreatedAt).HasColumnName("created_at");
        b.Property(e => e.UpdatedAt).HasColumnName("updated_at");

        b.HasIndex(e => e.IdempotencyKey).IsUnique();

        b.HasOne(e => e.Cliente)
         .WithMany()
         .HasForeignKey(e => e.ClienteId)
         .OnDelete(DeleteBehavior.Restrict);

        b.HasOne(e => e.Empleado)
         .WithMany(e => e.SolicitudesGestionadas)
         .HasForeignKey(e => e.EmpleadoId)
         .OnDelete(DeleteBehavior.Restrict);

        b.HasOne(e => e.Garantia)
         .WithMany()
         .HasForeignKey(e => e.GarantiaId)
         .OnDelete(DeleteBehavior.Restrict);

        b.HasOne(e => e.Aval)
         .WithMany()
         .HasForeignKey(e => e.AvalId)
         .OnDelete(DeleteBehavior.Restrict);

        b.HasOne(e => e.EmpleadoResolucion)
         .WithMany()
         .HasForeignKey(e => e.EmpleadoResolucionId)
         .OnDelete(DeleteBehavior.Restrict);
    }
}
using CreditoAmbar.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CreditoAmbar.Infrastructure.Persistence.Configurations;

public class CreditoConfiguration : IEntityTypeConfiguration<Credito>
{
    public void Configure(EntityTypeBuilder<Credito> b)
    {
        b.ToTable("credito");
        b.HasKey(e => e.Id);
        b.Property(e => e.Id).HasColumnName("id");
        b.Property(e => e.SolicitudId).HasColumnName("solicitud_id").IsRequired();
        b.Property(e => e.ClienteId).HasColumnName("cliente_id").IsRequired();
        b.Property(e => e.EmpleadoId).HasColumnName("empleado_id").IsRequired();
        b.Property(e => e.MontoOtorgado).HasColumnName("monto_otorgado").HasPrecision(10, 2).IsRequired();
        b.Property(e => e.TotalSemanas).HasColumnName("total_semanas").IsRequired();
        b.Property(e => e.MontoSemanal).HasColumnName("monto_semanal").HasPrecision(10, 2).IsRequired();
        b.Property(e => e.MultaPorCadaMil).HasColumnName("multa_por_cada_mil").HasPrecision(8, 2).HasDefaultValue(50m);
        b.Property(e => e.HoraLimitePago).HasColumnName("hora_limite_pago").HasDefaultValue(new TimeOnly(5, 30));
        b.Property(e => e.FechaInicio).HasColumnName("fecha_inicio").IsRequired();
        b.Property(e => e.FechaFinEstimada).HasColumnName("fecha_fin_estimada").IsRequired();
        b.Property(e => e.FechaFinReal).HasColumnName("fecha_fin_real");
        b.Property(e => e.Estado).HasColumnName("estado");
        b.Property(e => e.ClienteCumplido).HasColumnName("cliente_cumplido").HasDefaultValue(true);
        b.Property(e => e.SemanasCastigo).HasColumnName("semanas_castigo").HasDefaultValue((short)0);
        b.Property(e => e.SemanaActual).HasColumnName("semana_actual").HasDefaultValue((short)1);
        b.Property(e => e.EsRenovacion).HasColumnName("es_renovacion").HasDefaultValue(false);
        b.Property(e => e.CreditoOrigenId).HasColumnName("credito_origen_id");
        b.Property(e => e.CreatedAt).HasColumnName("created_at");
        b.Property(e => e.UpdatedAt).HasColumnName("updated_at");

        b.HasOne(e => e.Solicitud)
         .WithOne(s => s.Credito)
         .HasForeignKey<Credito>(e => e.SolicitudId);

        b.HasOne(e => e.Cliente)
         .WithMany(c => c.Creditos)
         .HasForeignKey(e => e.ClienteId)
         .OnDelete(DeleteBehavior.Restrict);

        b.HasOne(e => e.Empleado)
         .WithMany()
         .HasForeignKey(e => e.EmpleadoId)
         .OnDelete(DeleteBehavior.Restrict);

        b.HasOne(e => e.CreditoOrigen)
         .WithMany()
         .HasForeignKey(e => e.CreditoOrigenId)
         .OnDelete(DeleteBehavior.Restrict);
    }
}
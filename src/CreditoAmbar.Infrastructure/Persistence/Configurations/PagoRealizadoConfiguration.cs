using CreditoAmbar.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CreditoAmbar.Infrastructure.Persistence.Configurations;

public class PagoRealizadoConfiguration : IEntityTypeConfiguration<PagoRealizado>
{
    public void Configure(EntityTypeBuilder<PagoRealizado> b)
    {
        b.ToTable("pago_realizado");
        b.HasKey(e => e.Id);
        b.Property(e => e.Id).HasColumnName("id");
        b.Property(e => e.PagoProgramadoId).HasColumnName("pago_programado_id").IsRequired();
        b.Property(e => e.EmpleadoId).HasColumnName("empleado_id").IsRequired();
        b.Property(e => e.MontoPagado).HasColumnName("monto_pagado").HasPrecision(10, 2).IsRequired();
        b.Property(e => e.FechaHoraPago).HasColumnName("fecha_hora_pago");
        b.Property(e => e.PagoTardio).HasColumnName("pago_tardio").HasDefaultValue(false);
        b.Property(e => e.MultaCobrada).HasColumnName("multa_cobrada").HasPrecision(10, 2).HasDefaultValue(0m);
        b.Property(e => e.MetodoPago).HasColumnName("metodo_pago");
        b.Property(e => e.Observaciones).HasColumnName("observaciones");
        b.Property(e => e.IdempotencyKey).HasColumnName("idempotency_key").HasMaxLength(64).IsRequired();
        b.Property(e => e.CreatedAt).HasColumnName("created_at");

        b.HasIndex(e => e.IdempotencyKey).IsUnique();
        b.HasIndex(e => e.FechaHoraPago);

        b.HasOne(e => e.PagoProgramado)
         .WithOne(p => p.PagoRealizado)
         .HasForeignKey<PagoRealizado>(e => e.PagoProgramadoId);

        b.HasOne(e => e.Empleado)
         .WithMany()
         .HasForeignKey(e => e.EmpleadoId)
         .OnDelete(DeleteBehavior.Restrict);
    }
}
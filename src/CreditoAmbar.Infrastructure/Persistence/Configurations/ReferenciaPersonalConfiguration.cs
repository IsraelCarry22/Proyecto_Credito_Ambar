using CreditoAmbar.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CreditoAmbar.Infrastructure.Persistence.Configurations;

public class ReferenciaPersonalConfiguration : IEntityTypeConfiguration<ReferenciaPersonal>
{
    public void Configure(EntityTypeBuilder<ReferenciaPersonal> b)
    {
        b.ToTable("referencia_personal");
        b.HasKey(e => e.Id);
        b.Property(e => e.Id).HasColumnName("id");
        b.Property(e => e.ClienteId).HasColumnName("cliente_id").IsRequired();
        b.Property(e => e.NombreCompleto).HasColumnName("nombre_completo").HasMaxLength(150).IsRequired();
        b.Property(e => e.Parentesco).HasColumnName("parentesco").HasMaxLength(60).IsRequired();
        b.Property(e => e.Telefono).HasColumnName("telefono").HasMaxLength(15).IsRequired();
        b.Property(e => e.Direccion).HasColumnName("direccion");
        b.Property(e => e.CreatedAt).HasColumnName("created_at");

        b.HasOne(e => e.Cliente)
         .WithMany(c => c.Referencias)
         .HasForeignKey(e => e.ClienteId)
         .OnDelete(DeleteBehavior.Cascade);
    }
}
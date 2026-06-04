using CreditoAmbar.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CreditoAmbar.Infrastructure.Persistence.Configurations;

public class GarantiaConfiguration : IEntityTypeConfiguration<Garantia>
{
    public void Configure(EntityTypeBuilder<Garantia> b)
    {
        b.ToTable("garantia");
        b.HasKey(e => e.Id);
        b.Property(e => e.Id).HasColumnName("id");
        b.Property(e => e.ClienteId).HasColumnName("cliente_id").IsRequired();
        b.Property(e => e.Descripcion).HasColumnName("descripcion").HasMaxLength(200).IsRequired();
        b.Property(e => e.Tipo).HasColumnName("tipo");
        b.Property(e => e.ValorEstimado).HasColumnName("valor_estimado").HasPrecision(10, 2).IsRequired();
        b.Property(e => e.Marca).HasColumnName("marca").HasMaxLength(80);
        b.Property(e => e.Modelo).HasColumnName("modelo").HasMaxLength(80);
        b.Property(e => e.NumeroSerie).HasColumnName("numero_serie").HasMaxLength(100);
        b.Property(e => e.FotoUrl).HasColumnName("foto_url");
        b.Property(e => e.Estado).HasColumnName("estado");
        b.Property(e => e.Observaciones).HasColumnName("observaciones");
        b.Property(e => e.CreatedAt).HasColumnName("created_at");
        b.Property(e => e.UpdatedAt).HasColumnName("updated_at");

        b.HasOne(e => e.Cliente)
         .WithMany(c => c.Garantias)
         .HasForeignKey(e => e.ClienteId)
         .OnDelete(DeleteBehavior.Cascade);
    }
}
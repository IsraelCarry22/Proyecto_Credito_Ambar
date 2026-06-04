using CreditoAmbar.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CreditoAmbar.Infrastructure.Persistence.Configurations;

public class ViviendaConfiguration : IEntityTypeConfiguration<Vivienda>
{
    public void Configure(EntityTypeBuilder<Vivienda> b)
    {
        b.ToTable("vivienda");
        b.HasKey(e => e.Id);
        b.Property(e => e.Id).HasColumnName("id");
        b.Property(e => e.ClienteId).HasColumnName("cliente_id").IsRequired();
        b.Property(e => e.Tipo).HasColumnName("tipo");
        b.Property(e => e.Calle).HasColumnName("calle").HasMaxLength(120).IsRequired();
        b.Property(e => e.NumeroExterior).HasColumnName("numero_exterior").HasMaxLength(10);
        b.Property(e => e.NumeroInterior).HasColumnName("numero_interior").HasMaxLength(10);
        b.Property(e => e.Colonia).HasColumnName("colonia").HasMaxLength(100).IsRequired();
        b.Property(e => e.Municipio).HasColumnName("municipio").HasMaxLength(100).IsRequired();
        b.Property(e => e.Estado).HasColumnName("estado").HasMaxLength(80).IsRequired();
        b.Property(e => e.CodigoPostal).HasColumnName("codigo_postal").HasMaxLength(5).IsRequired();
        b.Property(e => e.Referencia).HasColumnName("referencia");
        b.Property(e => e.Latitud).HasColumnName("latitud").HasPrecision(10, 7);
        b.Property(e => e.Longitud).HasColumnName("longitud").HasPrecision(10, 7);
        b.Property(e => e.FotoUrl).HasColumnName("foto_url");
        b.Property(e => e.CreatedAt).HasColumnName("created_at");
        b.Property(e => e.UpdatedAt).HasColumnName("updated_at");

        b.HasOne(e => e.Cliente)
         .WithOne(c => c.Vivienda)
         .HasForeignKey<Vivienda>(e => e.ClienteId)
         .OnDelete(DeleteBehavior.Cascade);
    }
}
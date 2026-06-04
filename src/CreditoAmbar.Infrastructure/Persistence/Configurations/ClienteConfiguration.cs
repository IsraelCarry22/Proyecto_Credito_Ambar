using CreditoAmbar.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CreditoAmbar.Infrastructure.Persistence.Configurations;

public class ClienteConfiguration : IEntityTypeConfiguration<Cliente>
{
    public void Configure(EntityTypeBuilder<Cliente> b)
    {
        b.ToTable("cliente");
        b.HasKey(e => e.Id);
        b.Property(e => e.Id).HasColumnName("id");
        b.Property(e => e.EmpleadoRegistroId).HasColumnName("empleado_registro_id").IsRequired();
        b.Property(e => e.Nombre).HasColumnName("nombre").HasMaxLength(80).IsRequired();
        b.Property(e => e.ApellidoPaterno).HasColumnName("apellido_paterno").HasMaxLength(60).IsRequired();
        b.Property(e => e.ApellidoMaterno).HasColumnName("apellido_materno").HasMaxLength(60);
        b.Property(e => e.Curp).HasColumnName("curp").HasMaxLength(18);
        b.Property(e => e.Rfc).HasColumnName("rfc").HasMaxLength(13);
        b.Property(e => e.FechaNacimiento).HasColumnName("fecha_nacimiento");
        b.Property(e => e.TelefonoCelular).HasColumnName("telefono_celular").HasMaxLength(15).IsRequired();
        b.Property(e => e.TelefonoAdicional).HasColumnName("telefono_adicional").HasMaxLength(15);
        b.Property(e => e.Email).HasColumnName("email").HasMaxLength(150);
        b.Property(e => e.FotoUrl).HasColumnName("foto_url");
        b.Property(e => e.Activo).HasColumnName("activo").HasDefaultValue(true);
        b.Property(e => e.EsClienteCumplido).HasColumnName("es_cliente_cumplido").HasDefaultValue(false);
        b.Property(e => e.TotalCreditos).HasColumnName("total_creditos").HasDefaultValue((short)0);
        b.Property(e => e.CreatedAt).HasColumnName("created_at");
        b.Property(e => e.UpdatedAt).HasColumnName("updated_at");

        b.HasIndex(e => e.Curp).IsUnique().HasFilter("curp IS NOT NULL");
        b.HasIndex(e => e.Rfc).IsUnique().HasFilter("rfc IS NOT NULL");
        b.HasIndex(e => e.Nombre);
        b.HasIndex(e => e.ApellidoPaterno);

        b.HasOne(e => e.EmpleadoRegistro)
         .WithMany(e => e.ClientesRegistrados)
         .HasForeignKey(e => e.EmpleadoRegistroId)
         .OnDelete(DeleteBehavior.Restrict);
    }
}
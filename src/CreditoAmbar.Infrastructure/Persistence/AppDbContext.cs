using CreditoAmbar.Domain.Entities;
using CreditoAmbar.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace CreditoAmbar.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Empleado> Empleados => Set<Empleado>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Vivienda> Viviendas => Set<Vivienda>();
    public DbSet<ReferenciaPersonal> Referencias => Set<ReferenciaPersonal>();
    public DbSet<Aval> Avales => Set<Aval>();
    public DbSet<Garantia> Garantias => Set<Garantia>();
    public DbSet<SolicitudCredito> Solicitudes => Set<SolicitudCredito>();
    public DbSet<Credito> Creditos => Set<Credito>();
    public DbSet<HistorialEstadoCredito> HistorialEstados => Set<HistorialEstadoCredito>();
    public DbSet<CreditoGarantia> CreditoGarantias => Set<CreditoGarantia>();
    public DbSet<PagoProgramado> PagosProgramados => Set<PagoProgramado>();
    public DbSet<PagoRealizado> PagosRealizados => Set<PagoRealizado>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        base.OnModelCreating(mb);

        mb.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        // Registrar ENUMs de PostgreSQL con sus nombres exactos en BD
        mb.HasPostgresEnum<EstadoSolicitud>("public", "estado_solicitud");
        mb.HasPostgresEnum<EstadoCredito>("public", "estado_credito");
        mb.HasPostgresEnum<EstadoPago>("public", "estado_pago");
        mb.HasPostgresEnum<TipoPago>("public", "tipo_pago");
        mb.HasPostgresEnum<EstadoGarantia>("public", "estado_garantia");
        mb.HasPostgresEnum<TipoGarantia>("public", "tipo_garantia");
        mb.HasPostgresEnum<MetodoPago>("public", "metodo_pago");
        mb.HasPostgresEnum<TipoVivienda>("public", "tipo_vivienda");
    }

    public override Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            if (entry.State == EntityState.Added)
                entry.Entity.CreatedAt = DateTime.UtcNow;

            if (entry.State == EntityState.Modified)
                entry.Entity.UpdatedAt = DateTime.UtcNow;
        }

        return base.SaveChangesAsync(ct);
    }
}
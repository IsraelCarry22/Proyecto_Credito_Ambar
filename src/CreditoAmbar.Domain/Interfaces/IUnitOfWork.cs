using CreditoAmbar.Domain.Entities;

namespace CreditoAmbar.Domain.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IRepository<Empleado> Empleados { get; }
    IRepository<Cliente> Clientes { get; }
    IRepository<Vivienda> Viviendas { get; }
    IRepository<ReferenciaPersonal> Referencias { get; }
    IRepository<Aval> Avales { get; }
    IRepository<Garantia> Garantias { get; }
    IRepository<SolicitudCredito> Solicitudes { get; }
    IRepository<Credito> Creditos { get; }
    IRepository<HistorialEstadoCredito> HistorialEstados { get; }
    IRepository<CreditoGarantia> CreditoGarantias { get; }
    IRepository<PagoProgramado> PagosProgramados { get; }
    IRepository<PagoRealizado> PagosRealizados { get; }

    Task<int> SaveChangesAsync(CancellationToken ct = default);
    Task BeginTransactionAsync(CancellationToken ct = default);
    Task CommitTransactionAsync(CancellationToken ct = default);
    Task RollbackTransactionAsync(CancellationToken ct = default);
}
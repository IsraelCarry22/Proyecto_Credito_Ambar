using CreditoAmbar.Domain.Entities;
using CreditoAmbar.Domain.Interfaces;
using CreditoAmbar.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore.Storage;

namespace CreditoAmbar.Infrastructure.Persistence;

public class UnitOfWork(AppDbContext context) : IUnitOfWork
{
    private readonly AppDbContext _context = context;
    private IDbContextTransaction? _transaction;

    // Repositorios — se instancian lazy (solo cuando se usan)
    public IRepository<Empleado> Empleados => new Repository<Empleado>(_context);
    public IRepository<Cliente> Clientes => new Repository<Cliente>(_context);
    public IRepository<Vivienda> Viviendas => new Repository<Vivienda>(_context);
    public IRepository<ReferenciaPersonal> Referencias => new Repository<ReferenciaPersonal>(_context);
    public IRepository<Aval> Avales => new Repository<Aval>(_context);
    public IRepository<Garantia> Garantias => new Repository<Garantia>(_context);
    public IRepository<SolicitudCredito> Solicitudes => new Repository<SolicitudCredito>(_context);
    public IRepository<Credito> Creditos => new Repository<Credito>(_context);
    public IRepository<HistorialEstadoCredito> HistorialEstados => new Repository<HistorialEstadoCredito>(_context);
    public IRepository<CreditoGarantia> CreditoGarantias => new Repository<CreditoGarantia>(_context);
    public IRepository<PagoProgramado> PagosProgramados => new Repository<PagoProgramado>(_context);
    public IRepository<PagoRealizado> PagosRealizados => new Repository<PagoRealizado>(_context);

    public async Task<int> SaveChangesAsync(CancellationToken ct = default)
        => await _context.SaveChangesAsync(ct);

    public async Task BeginTransactionAsync(CancellationToken ct = default)
        => _transaction = await _context.Database.BeginTransactionAsync(ct);

    public async Task CommitTransactionAsync(CancellationToken ct = default)
    {
        if (_transaction is not null)
            await _transaction.CommitAsync(ct);
    }

    public async Task RollbackTransactionAsync(CancellationToken ct = default)
    {
        if (_transaction is not null)
            await _transaction.RollbackAsync(ct);
    }

    public void Dispose()
    {
        _transaction?.Dispose();
        _context.Dispose();
    }
}
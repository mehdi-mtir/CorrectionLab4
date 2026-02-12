using Orders.API.Domain.Interfaces;

namespace Orders.API.Infrastructure.Data;

public interface IUnitOfWork : IDisposable
{
    IOrderRepository Orders { get; }
    
    Task<int> CommitAsync(CancellationToken cancellationToken = default);
    Task BeginTransactionAsync(CancellationToken cancellationToken = default);
    Task CommitTransactionAsync(CancellationToken cancellationToken = default);
    Task RollbackTransactionAsync(CancellationToken cancellationToken = default);
}

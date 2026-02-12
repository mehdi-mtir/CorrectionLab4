using Catalog.API.Repositories;

namespace Catalog.API.Data;

public interface IUnitOfWork : IDisposable
{
    IProductRepository Products { get; }
    
    Task<int> CommitAsync(CancellationToken cancellationToken = default);
    Task BeginTransactionAsync(CancellationToken cancellationToken = default);
    Task CommitTransactionAsync(CancellationToken cancellationToken = default);
    Task RollbackTransactionAsync(CancellationToken cancellationToken = default);
}

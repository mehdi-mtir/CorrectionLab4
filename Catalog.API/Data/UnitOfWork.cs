using Catalog.API.Repositories;
using Microsoft.EntityFrameworkCore.Storage;

namespace Catalog.API.Data;

public class UnitOfWork : IUnitOfWork
{
    private readonly CatalogDbContext _context;
    private readonly ILogger<UnitOfWork> _logger;
    private readonly ILoggerFactory _loggerFactory;
    private IDbContextTransaction? _transaction;
    private bool _disposed = false;
    private IProductRepository? _productRepository;

    public UnitOfWork(CatalogDbContext context, ILogger<UnitOfWork> logger, ILoggerFactory loggerFactory)
    {
        _context = context;
        _logger = logger;
        _loggerFactory = loggerFactory;
    }

    public IProductRepository Products
    {
        get
        {
            if (_productRepository == null)
            {
                var logger = _loggerFactory.CreateLogger<SqlProductRepository>();
                _productRepository = new SqlProductRepository(_context, logger);
            }
            return _productRepository;
        }
    }

    public async Task<int> CommitAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Committing changes to database");
        var result = await _context.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Successfully committed {Count} changes", result);
        return result;
    }

    public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction != null)
            throw new InvalidOperationException("A transaction is already in progress");

        _logger.LogInformation("Beginning new transaction");
        _transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
    }

    public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction == null)
            throw new InvalidOperationException("No transaction in progress");

        try
        {
            _logger.LogInformation("Committing transaction");
            await _context.SaveChangesAsync(cancellationToken);
            await _transaction.CommitAsync(cancellationToken);
            _logger.LogInformation("Transaction committed successfully");
        }
        finally
        {
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public async Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction == null)
        {
            _logger.LogWarning("Attempted to rollback but no transaction in progress");
            return;
        }

        try
        {
            _logger.LogWarning("Rolling back transaction");
            await _transaction.RollbackAsync(cancellationToken);
            _logger.LogInformation("Transaction rolled back successfully");
        }
        finally
        {
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!_disposed && disposing)
        {
            _transaction?.Dispose();
            _context.Dispose();
        }
        _disposed = true;
    }
}

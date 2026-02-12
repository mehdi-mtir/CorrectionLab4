using Microsoft.EntityFrameworkCore;
using Orders.API.Domain.Entities;
using Orders.API.Domain.Interfaces;
using Orders.API.Infrastructure.Data;

namespace Orders.API.Infrastructure.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly OrdersDbContext _context;
    private readonly ILogger<OrderRepository> _logger;

    public OrderRepository(OrdersDbContext context, ILogger<OrderRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Order?> GetByIdAsync(int id, bool includeItems = true)
    {
        var query = _context.Orders.AsQueryable();
        if (includeItems)
            query = query.Include(o => o.Items);
        return await query.FirstOrDefaultAsync(o => o.Id == id);
    }

    public async Task<IEnumerable<Order>> GetByCustomerIdAsync(string customerId)
    {
        return await _context.Orders
            .Include(o => o.Items)
            .Where(o => o.CustomerId == customerId)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync();
    }

    public Task<Order> CreateAsync(Order order)
    {
        _context.Orders.Add(order);
        // Sauvegarde gérée par UnitOfWork
        return Task.FromResult(order);
    }

    public Task UpdateAsync(Order order)
    {
        _context.Orders.Update(order);
        // Sauvegarde gérée par UnitOfWork
        return Task.CompletedTask;
    }

    public async Task DeleteAsync(int id)
    {
        var order = await GetByIdAsync(id, includeItems: false);
        if (order != null)
            _context.Orders.Remove(order);
        // Sauvegarde gérée par UnitOfWork
    }
}

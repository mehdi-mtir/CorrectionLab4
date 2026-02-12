using Catalog.API.Data;
using Catalog.API.Models;
using Microsoft.EntityFrameworkCore;

namespace Catalog.API.Repositories;

public class SqlProductRepository : IProductRepository
{
    private readonly CatalogDbContext _context;
    private readonly ILogger<SqlProductRepository> _logger;

    public SqlProductRepository(CatalogDbContext context, ILogger<SqlProductRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<IEnumerable<Product>> GetAllAsync(string? category = null)
    {
        _logger.LogInformation("Récupération des produits. Catégorie: {Category}", category ?? "toutes");
        
        var query = _context.Products.AsQueryable();
        
        if (!string.IsNullOrWhiteSpace(category))
        {
            query = query.Where(p => p.Category.ToLower() == category.ToLower());
        }
        
        return await query.OrderByDescending(p => p.CreatedDate).ToListAsync();
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        return await _context.Products.FindAsync(id);
    }

    public Task<Product> CreateAsync(Product product)
    {
        product.CreatedDate = DateTime.UtcNow;
        _context.Products.Add(product);
        // Ne pas sauvegarder ici - géré par le UnitOfWork
        return Task.FromResult(product);
    }

    public async Task<Product?> UpdateAsync(int id, Product product)
    {
        var existingProduct = await _context.Products.FindAsync(id);
        if (existingProduct == null) return null;
        
        existingProduct.Name = product.Name;
        existingProduct.Description = product.Description;
        existingProduct.Price = product.Price;
        existingProduct.StockQuantity = product.StockQuantity;
        existingProduct.Category = product.Category;
        existingProduct.ImageUrl = product.ImageUrl;
        existingProduct.UpdatedDate = DateTime.UtcNow;
        
        // Ne pas sauvegarder ici - géré par le UnitOfWork
        return existingProduct;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product == null) return false;
        
        _context.Products.Remove(product);
        // Ne pas sauvegarder ici - géré par le UnitOfWork
        return true;
    }

    public async Task<IEnumerable<Product>> SearchByNameAsync(string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
            return await GetAllAsync();
        
        return await _context.Products
            .Where(p => EF.Functions.Like(p.Name, $"%{searchTerm}%"))
            .OrderByDescending(p => p.CreatedDate)
            .ToListAsync();
    }

    public async Task<bool> ExistsByNameAsync(string name, int? excludeId = null)
    {
        var query = _context.Products.AsQueryable();
        query = query.Where(p => p.Name.ToLower() == name.ToLower());
        
        if (excludeId.HasValue)
            query = query.Where(p => p.Id != excludeId.Value);
        
        return await query.AnyAsync();
    }
}

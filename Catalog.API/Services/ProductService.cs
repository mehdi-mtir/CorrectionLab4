using Catalog.API.Data;
using Catalog.API.DTOs;
using Catalog.API.Models;

namespace Catalog.API.Services;

public class ProductService : IProductService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<ProductService> _logger;

    public ProductService(IUnitOfWork unitOfWork, ILogger<ProductService> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<ProductDto> CreateProductAsync(CreateProductDto dto)
    {
        try
        {
            if (await _unitOfWork.Products.ExistsByNameAsync(dto.Name))
                throw new InvalidOperationException($"Un produit '{dto.Name}' existe déjà");

            var product = new Product
            {
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                StockQuantity = dto.StockQuantity,
                Category = dto.Category,
                ImageUrl = dto.ImageUrl
            };

            await _unitOfWork.Products.CreateAsync(product);
            await _unitOfWork.CommitAsync();

            _logger.LogInformation("Produit créé avec succès: {ProductId}", product.Id);

            return MapToDto(product);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la création du produit");
            throw;
        }
    }

    public async Task<ProductDto?> UpdateProductAsync(int productId, UpdateProductDto dto)
    {
        try
        {
            await _unitOfWork.BeginTransactionAsync();

            var product = await _unitOfWork.Products.GetByIdAsync(productId);
            if (product == null)
            {
                await _unitOfWork.RollbackTransactionAsync();
                return null;
            }

            product.Name = dto.Name;
            product.Description = dto.Description;
            product.Price = dto.Price;
            product.StockQuantity = dto.StockQuantity;
            product.Category = dto.Category;
            product.ImageUrl = dto.ImageUrl;
            product.UpdatedDate = DateTime.UtcNow;

            await _unitOfWork.Products.UpdateAsync(productId, product);
            await _unitOfWork.CommitTransactionAsync();

            _logger.LogInformation("Produit {ProductId} mis à jour avec succès", productId);

            return MapToDto(product);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la mise à jour du produit {ProductId}", productId);
            await _unitOfWork.RollbackTransactionAsync();
            throw;
        }
    }

    private static ProductDto MapToDto(Product product)
    {
        return new ProductDto
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            StockQuantity = product.StockQuantity,
            Category = product.Category,
            ImageUrl = product.ImageUrl,
            CreatedDate = product.CreatedDate,
            UpdatedDate = product.UpdatedDate
        };
    }
}

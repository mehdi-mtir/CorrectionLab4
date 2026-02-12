using Catalog.API.DTOs;

namespace Catalog.API.Services;

public interface IProductService
{
    Task<ProductDto> CreateProductAsync(CreateProductDto dto);
    Task<ProductDto?> UpdateProductAsync(int productId, UpdateProductDto dto);
}

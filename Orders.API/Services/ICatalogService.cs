using Orders.API.Application.DTOs;

namespace Orders.API.Services;

public interface ICatalogService
{
    Task<CatalogProductDto?> GetProductAsync(int productId);
    Task<bool> CheckProductAvailabilityAsync(int productId, int quantity);
}

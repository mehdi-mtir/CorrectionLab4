using Orders.API.Application.DTOs;

namespace Orders.API.Services;

public class CatalogService : ICatalogService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<CatalogService> _logger;

    public CatalogService(HttpClient httpClient, ILogger<CatalogService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<CatalogProductDto?> GetProductAsync(int productId)
    {
        try
        {
            _logger.LogInformation("Calling Catalog API for product {ProductId}", productId);
            
            var response = await _httpClient.GetAsync($"/api/products/{productId}");
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Product {ProductId} not found in catalog", productId);
                return null;
            }

            var product = await response.Content.ReadFromJsonAsync<CatalogProductDto>();
            _logger.LogInformation("Product {ProductId} found: {ProductName}", productId, product?.Name);
            
            return product;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calling Catalog service for product {ProductId}", productId);
            return null;
        }
    }

    public async Task<bool> CheckProductAvailabilityAsync(int productId, int quantity)
    {
        try
        {
            _logger.LogInformation("Checking availability for product {ProductId}, quantity {Quantity}", productId, quantity);

            var response = await _httpClient.GetAsync($"/api/products/{productId}/availability?quantity={quantity}");
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Cannot check availability for product {ProductId}", productId);
                return false;
            }

            var result = await response.Content.ReadFromJsonAsync<ProductAvailabilityDto>();
            _logger.LogInformation("Product {ProductId} availability: {IsAvailable}", productId, result?.IsAvailable);
            
            return result?.IsAvailable ?? false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking product availability");
            return false;
        }
    }
}

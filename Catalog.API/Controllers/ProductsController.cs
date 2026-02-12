using Catalog.API.Data;
using Catalog.API.DTOs;
using Catalog.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace Catalog.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IProductService _productService;
    private readonly ILogger<ProductsController> _logger;

    public ProductsController(
        IUnitOfWork unitOfWork,
        IProductService productService,
        ILogger<ProductsController> logger)
    {
        _unitOfWork = unitOfWork;
        _productService = productService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProductDto>>> GetProducts([FromQuery] string? category = null)
    {
        var products = await _unitOfWork.Products.GetAllAsync(category);
        var dtos = products.Select(p => new ProductDto
        {
            Id = p.Id,
            Name = p.Name,
            Description = p.Description,
            Price = p.Price,
            StockQuantity = p.StockQuantity,
            Category = p.Category,
            ImageUrl = p.ImageUrl,
            CreatedDate = p.CreatedDate,
            UpdatedDate = p.UpdatedDate
        });
        return Ok(dtos);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ProductDto>> GetProduct(int id)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(id);
        if (product == null)
            return NotFound(new { message = $"Product {id} not found" });

        return Ok(new ProductDto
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
        });
    }

    [HttpGet("{id}/availability")]
    public async Task<ActionResult> CheckAvailability(int id, [FromQuery] int quantity = 1)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(id);
        if (product == null)
            return NotFound(new { message = $"Product {id} not found" });

        var available = product.StockQuantity >= quantity;
        return Ok(new
        {
            productId = id,
            productName = product.Name,
            requestedQuantity = quantity,
            availableStock = product.StockQuantity,
            isAvailable = available,
            message = available ? $"{quantity} unit(s) available" : $"Only {product.StockQuantity} unit(s) in stock"
        });
    }

    [HttpPost]
    public async Task<ActionResult<ProductDto>> CreateProduct([FromBody] CreateProductDto createDto)
    {
        try
        {
            var product = await _productService.CreateProductAsync(createDto);
            return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, product);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ProductDto>> UpdateProduct(int id, [FromBody] UpdateProductDto updateDto)
    {
        try
        {
            var product = await _productService.UpdateProductAsync(id, updateDto);
            if (product == null)
                return NotFound(new { message = $"Product {id} not found" });
            return Ok(product);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating product {ProductId}", id);
            return BadRequest(new { message = "Error updating product" });
        }
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteProduct(int id)
    {
        await _unitOfWork.BeginTransactionAsync();
        try
        {
            var deleted = await _unitOfWork.Products.DeleteAsync(id);
            if (!deleted)
            {
                await _unitOfWork.RollbackTransactionAsync();
                return NotFound(new { message = $"Product {id} not found" });
            }
            await _unitOfWork.CommitTransactionAsync();
            return NoContent();
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync();
            _logger.LogError(ex, "Error deleting product");
            throw;
        }
    }
}

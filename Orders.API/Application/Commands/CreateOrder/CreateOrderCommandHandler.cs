using MediatR;
using Orders.API.Application.DTOs;
using Orders.API.Domain.Entities;
using Orders.API.Infrastructure.Data;
using Orders.API.Services;

namespace Orders.API.Application.Commands.CreateOrder;

public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, OrderDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICatalogService _catalogService;
    private readonly ILogger<CreateOrderCommandHandler> _logger;

    public CreateOrderCommandHandler(
        IUnitOfWork unitOfWork,
        ICatalogService catalogService,
        ILogger<CreateOrderCommandHandler> logger)
    {
        _unitOfWork = unitOfWork;
        _catalogService = catalogService;
        _logger = logger;
    }

    public async Task<OrderDto> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Creating order for customer {CustomerId}", request.CustomerId);

        try
        {
            await _unitOfWork.BeginTransactionAsync(cancellationToken);

            // Valider les produits
            foreach (var item in request.Items)
            {
                var product = await _catalogService.GetProductAsync(item.ProductId);
                if (product == null)
                    throw new InvalidOperationException($"Product {item.ProductId} not found in catalog");

                var isAvailable = await _catalogService.CheckProductAvailabilityAsync(item.ProductId, item.Quantity);
                if (!isAvailable)
                    throw new InvalidOperationException($"Product {product.Name} is not available in requested quantity");

                item.UnitPrice = product.Price;
                item.ProductName = product.Name;
            }

            var order = new Order
            {
                CustomerId = request.CustomerId,
                ShippingAddress = request.ShippingAddress,
                OrderDate = DateTime.UtcNow,
                Status = OrderStatus.Pending
            };

            foreach (var itemDto in request.Items)
            {
                order.Items.Add(new OrderItem
                {
                    ProductId = itemDto.ProductId,
                    ProductName = itemDto.ProductName,
                    UnitPrice = itemDto.UnitPrice,
                    Quantity = itemDto.Quantity
                });
            }

            order.CalculateTotal();

            var createdOrder = await _unitOfWork.Orders.CreateAsync(order);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            _logger.LogInformation("Order {OrderId} created successfully", createdOrder.Id);

            return new OrderDto
            {
                Id = createdOrder.Id,
                CustomerId = createdOrder.CustomerId,
                OrderDate = createdOrder.OrderDate,
                Status = createdOrder.Status.ToString(),
                TotalAmount = createdOrder.TotalAmount,
                ShippingAddress = createdOrder.ShippingAddress,
                Items = createdOrder.Items.Select(i => new OrderItemDto
                {
                    Id = i.Id,
                    ProductId = i.ProductId,
                    ProductName = i.ProductName,
                    UnitPrice = i.UnitPrice,
                    Quantity = i.Quantity,
                    Subtotal = i.Subtotal
                }).ToList()
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating order");
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }
}

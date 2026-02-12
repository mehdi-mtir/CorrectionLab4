using MediatR;
using Orders.API.Application.DTOs;

namespace Orders.API.Application.Commands.CreateOrder;

public class CreateOrderCommand : IRequest<OrderDto>
{
    public required string CustomerId { get; set; }
    public string? ShippingAddress { get; set; }
    public List<CreateOrderItemDto> Items { get; set; } = new();
}

public class CreateOrderItemDto
{
    public int ProductId { get; set; }
    public required string ProductName { get; set; }
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
}

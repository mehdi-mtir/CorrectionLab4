namespace Orders.API.Domain.Entities;

public class Order
{
    public int Id { get; set; }
    public required string CustomerId { get; set; }
    public DateTime OrderDate { get; set; } = DateTime.UtcNow;
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    public decimal TotalAmount { get; private set; }
    public string? ShippingAddress { get; set; }
    public DateTime? ShippedDate { get; set; }
    public DateTime? DeliveredDate { get; set; }

    public List<OrderItem> Items { get; set; } = new();

    public void CalculateTotal()
    {
        TotalAmount = Items.Sum(item => item.UnitPrice * item.Quantity);
    }

    public void UpdateStatus(OrderStatus newStatus)
    {
        if (Status == OrderStatus.Cancelled)
            throw new InvalidOperationException("Cannot update a cancelled order");

        if (newStatus == OrderStatus.Shipped)
            ShippedDate = DateTime.UtcNow;
        else if (newStatus == OrderStatus.Delivered)
            DeliveredDate = DateTime.UtcNow;

        Status = newStatus;
    }
}

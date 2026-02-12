using Microsoft.EntityFrameworkCore;
using Orders.API.Domain.Entities;

namespace Orders.API.Infrastructure.Data;

public class OrdersDbContext : DbContext
{
    public OrdersDbContext(DbContextOptions<OrdersDbContext> options) : base(options) { }

    public DbSet<Order> Orders { get; set; } = null!;
    public DbSet<OrderItem> OrderItems { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Order>(entity =>
        {
            entity.ToTable("Orders");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.CustomerId).IsRequired().HasMaxLength(100);
            entity.Property(e => e.TotalAmount).HasColumnType("decimal(18,2)");
            entity.Property(e => e.Status).HasConversion<string>().HasMaxLength(20);
            entity.Property(e => e.ShippingAddress).HasMaxLength(500);

            entity.HasIndex(e => e.CustomerId).HasDatabaseName("IX_Orders_CustomerId");
            entity.HasIndex(e => e.OrderDate).HasDatabaseName("IX_Orders_OrderDate");
            entity.HasIndex(e => e.Status).HasDatabaseName("IX_Orders_Status");

            entity.HasMany(e => e.Items)
                .WithOne(e => e.Order)
                .HasForeignKey(e => e.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            // Seed data pour Order - utiliser une propriété shadow ou ignorer TotalAmount
            entity.HasData(new
            {
                Id = 1,
                CustomerId = "DEMO001",
                OrderDate = new DateTime(2024, 2, 15, 10, 30, 0, DateTimeKind.Utc),
                Status = OrderStatus.Delivered,
                TotalAmount = 1649.98m, // Utiliser une valeur calculée directement
                ShippingAddress = "123 Demo Street, Paris, France",
                ShippedDate = new DateTime(2024, 2, 16, 14, 0, 0, DateTimeKind.Utc),
                DeliveredDate = new DateTime(2024, 2, 18, 16, 30, 0, DateTimeKind.Utc)
            });
        });

        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.ToTable("OrderItems");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.ProductName).IsRequired().HasMaxLength(200);
            entity.Property(e => e.UnitPrice).HasColumnType("decimal(18,2)");

            entity.HasIndex(e => e.ProductId).HasDatabaseName("IX_OrderItems_ProductId");

            // Seed data pour OrderItems
            entity.HasData(
                new 
                { 
                    Id = 1, 
                    OrderId = 1, 
                    ProductId = 1, 
                    ProductName = "Laptop Dell XPS 15", 
                    UnitPrice = 1499.99m, 
                    Quantity = 1 
                },
                new 
                { 
                    Id = 2, 
                    OrderId = 1, 
                    ProductId = 4, 
                    ProductName = "Sony WH-1000XM5", 
                    UnitPrice = 149.99m, 
                    Quantity = 1 
                }
            );
        });
    }
}

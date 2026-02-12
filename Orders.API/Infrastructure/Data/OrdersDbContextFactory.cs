using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Orders.API.Infrastructure.Data;

/// <summary>
/// Factory pour la création de migrations EF Core sans nécessiter une connexion DB active
/// </summary>
public class OrdersDbContextFactory : IDesignTimeDbContextFactory<OrdersDbContext>
{
    public OrdersDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<OrdersDbContext>();
        
        // Connection string pour la création de migrations uniquement
        // Elle n'a pas besoin d'être valide car les migrations ne se connectent pas à la DB
        var connectionString = "Server=localhost;Port=3307;Database=ordersdb;User=root;Password=mypassword;";
        
        optionsBuilder.UseMySql(
            connectionString,
            new MySqlServerVersion(new Version(8, 0, 0)),
            mySqlOptions => mySqlOptions.EnableRetryOnFailure()
        );

        return new OrdersDbContext(optionsBuilder.Options);
    }
}

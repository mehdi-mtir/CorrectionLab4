using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Catalog.API.Data;

/// <summary>
/// Factory pour la création de migrations EF Core sans nécessiter une connexion DB active
/// </summary>
public class CatalogDbContextFactory : IDesignTimeDbContextFactory<CatalogDbContext>
{
    public CatalogDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<CatalogDbContext>();
        
        // Connection string pour la création de migrations uniquement
        // Elle n'a pas besoin d'être valide car les migrations ne se connectent pas à la DB
        var connectionString = "Server=localhost;Port=3306;Database=catalogdb;User=root;Password=mypassword;";
        
        optionsBuilder.UseMySql(
            connectionString,
            new MySqlServerVersion(new Version(8, 0, 0)),
            mySqlOptions => mySqlOptions.EnableRetryOnFailure()
        );

        return new CatalogDbContext(optionsBuilder.Options);
    }
}

// ============================================================================
// Chapter 4, Course 3 Quiz — Entity Framework Core Basics
// ============================================================================
// This quiz uses a REAL SQLite database (in-memory, created per test run —
// no server, fully offline). Your job: finish the entity model, the
// DbContext, and the query methods.
//
// Run `dotnet test` after each change to check your work.
// ============================================================================

using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Quiz;

public class EfCoreTests : IDisposable
{
    private readonly SqliteConnection connection;
    private readonly ShopContext context;

    public EfCoreTests()
    {
        // An in-memory SQLite database that lives as long as the connection:
        connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();

        DbContextOptions<ShopContext> options = new DbContextOptionsBuilder<ShopContext>()
            .UseSqlite(connection)
            .Options;

        context = new ShopContext(options);
        context.Database.EnsureCreated();

        // Seed data:
        context.Products.AddRange(
            new Product { Name = "Laptop", Category = "Electronics", Price = 999.99m, Stock = 5 },
            new Product { Name = "Apple", Category = "Food", Price = 1.20m, Stock = 100 },
            new Product { Name = "Desk", Category = "Furniture", Price = 249.00m, Stock = 0 },
            new Product { Name = "Mouse", Category = "Electronics", Price = 24.99m, Stock = 50 });
        context.SaveChanges();
    }

    public void Dispose()
    {
        context.Dispose();
        connection.Dispose();
    }

    // ----------------------------------------------------------------------------
    // Test 1: The model maps to a table
    // ----------------------------------------------------------------------------
    // ShopContext must expose a DbSet<Product> so EF Core creates the Products
    // table. Seed data proves the mapping works.
    [Fact]
    public void Context_MapsProductTable()
    {
        Assert.Equal(4, context.Products.Count());
    }

    // ----------------------------------------------------------------------------
    // Test 2: Query with LINQ — Where + OrderBy
    // ----------------------------------------------------------------------------
    // CheapProducts(maxPrice) must return product names priced at or below
    // maxPrice, sorted by price ascending.
    [Fact]
    public void CheapProducts_FiltersAndSorts()
    {
        List<string> result = ShopQueries.CheapProducts(context, 50m);

        Assert.Equal(new[] { "Apple", "Mouse" }, result);
    }

    // ----------------------------------------------------------------------------
    // Test 3: Aggregation — Sum
    // ----------------------------------------------------------------------------
    // TotalStock() must return the sum of all product stock (155).
    [Fact]
    public void TotalStock_SumsInventory()
    {
        Assert.Equal(155, ShopQueries.TotalStock(context));
    }

    // ----------------------------------------------------------------------------
    // Test 4: Tracking — update an entity and SaveChanges
    // ----------------------------------------------------------------------------
    // Restock(productId, amount) must add `amount` to the product's stock
    // and persist it (SaveChanges). Returns the new stock.
    [Fact]
    public void Restock_UpdatesAndPersists()
    {
        int newStock = ShopQueries.Restock(context, 1, 10);   // Laptop: 5 + 10

        Assert.Equal(15, newStock);
        Assert.Equal(15, context.Products.Single(p => p.Id == 1).Stock);
    }

    // ----------------------------------------------------------------------------
    // Test 5: Delete — remove and persist
    // ----------------------------------------------------------------------------
    // RemoveProduct(productId) must delete the product and persist it.
    // Returns true when something was removed, false when not found.
    [Fact]
    public void RemoveProduct_DeletesAndPersists()
    {
        Assert.True(ShopQueries.RemoveProduct(context, 2));    // Apple
        Assert.Equal(3, context.Products.Count());

        Assert.False(ShopQueries.RemoveProduct(context, 999)); // missing
    }

    // ----------------------------------------------------------------------------
    // Test 6: Grouping — count per category
    // ----------------------------------------------------------------------------
    // CountByCategory() must return a dictionary of category → product count
    // (Electronics: 2, Food: 1, Furniture: 1).
    [Fact]
    public void CountByCategory_GroupsResults()
    {
        Dictionary<string, int> counts = ShopQueries.CountByCategory(context);

        Assert.Equal(2, counts["Electronics"]);
        Assert.Equal(1, counts["Food"]);
        Assert.Equal(1, counts["Furniture"]);
    }
}

// ----------------------------------------------------------------------------
// Shared types — given.
// ----------------------------------------------------------------------------
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public decimal Price { get; set; }
    public int Stock { get; set; }
}
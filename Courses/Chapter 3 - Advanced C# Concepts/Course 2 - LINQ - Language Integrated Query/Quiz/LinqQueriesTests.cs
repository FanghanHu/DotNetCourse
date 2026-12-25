// ============================================================================
// Chapter 3, Course 2 Quiz — LINQ
// ============================================================================
// Your job: implement the LINQ-based methods in `LinqQueries.cs` so that
// the tests below pass. Run `dotnet test` after each change.
//
// Hints:
//   - The Example project's `Program.cs` shows every concept you need.
//   - Do NOT modify the test assertions — only fill in `LinqQueries.cs`.
// ============================================================================

namespace Quiz;

public class LinqQueriesTests
{
    // Shared test data:
    private static List<Product> CreateProducts() => new()
    {
        new Product("Laptop", "Electronics", 999.99m, 5),
        new Product("Mouse", "Electronics", 24.99m, 50),
        new Product("Apple", "Food", 1.20m, 100),
        new Product("Bread", "Food", 3.50m, 20),
        new Product("Desk", "Furniture", 249.00m, 3)
    };

    // ----------------------------------------------------------------------------
    // Test 1: Where — filter
    // ----------------------------------------------------------------------------
    // CheapProducts(products, maxPrice) must return the names of products
    // priced at or below maxPrice. Use Where + Select + ToList.
    [Fact]
    public void CheapProducts_FiltersByPrice()
    {
        List<string> result = LinqQueries.CheapProducts(CreateProducts(), 5.00m);

        Assert.Equal(new[] { "Apple", "Bread" }, result);
    }

    // ----------------------------------------------------------------------------
    // Test 2: OrderBy — sort by key
    // ----------------------------------------------------------------------------
    // ByStock(products) must return names sorted by stock quantity,
    // LOWEST first. Use OrderBy. (Ties keep their original order —
    // OrderBy is a STABLE sort, like JavaScript's Array.sort.)
    [Fact]
    public void ByStock_SortsAscending()
    {
        List<string> result = LinqQueries.ByStock(CreateProducts());

        // Stocks: Desk 3, Laptop 5, Bread 20, Mouse 50, Apple 100
        Assert.Equal(new[] { "Desk", "Laptop", "Bread", "Mouse", "Apple" }, result);
    }

    // ----------------------------------------------------------------------------
    // Test 3: Aggregates — Sum
    // ----------------------------------------------------------------------------
    // TotalValue(products) must return the sum of Price * Stock for every
    // product (inventory value). Use Sum with a selector.
    [Fact]
    public void TotalValue_SumsInventoryValue()
    {
        decimal total = LinqQueries.TotalValue(CreateProducts());

        // 999.99*5 + 24.99*50 + 1.20*100 + 3.50*20 + 249.00*3 = 7186.45
        Assert.Equal(7186.45m, total);
    }

    // ----------------------------------------------------------------------------
    // Test 4: FirstOrDefault — safe lookup
    // ----------------------------------------------------------------------------
    // FindByName(products, name) must return the matching Product, or null
    // when there is no match (no exception!). Use FirstOrDefault.
    [Fact]
    public void FindByName_ReturnsNullWhenMissing()
    {
        List<Product> products = CreateProducts();

        Assert.Equal("Laptop", FindByName(products, "Laptop")?.Name);
        Assert.Null(FindByName(products, "Phone"));
    }

    // ----------------------------------------------------------------------------
    // Test 5: Chaining — filter, sort, project in one pipeline
    // ----------------------------------------------------------------------------
    // TopExpensiveInCategory(products, category, count) must return the
    // names of the `count` most expensive products in `category`, sorted
    // most expensive first. Chain Where → OrderByDescending → Select →
    // Take → ToList.
    [Fact]
    public void TopExpensiveInCategory_ChainsOperations()
    {
        List<string> result = LinqQueries.TopExpensiveInCategory(CreateProducts(), "Electronics", 1);

        Assert.Equal(new[] { "Laptop" }, result);

        List<string> food = LinqQueries.TopExpensiveInCategory(CreateProducts(), "Food", 2);
        Assert.Equal(new[] { "Bread", "Apple" }, food);
    }

    // ----------------------------------------------------------------------------
    // Test 6: Any — existence check
    // ----------------------------------------------------------------------------
    // HasLowStock(products, threshold) must return true when ANY product
    // has stock strictly below the threshold. Use Any.
    [Fact]
    public void HasLowStock_ChecksExistence()
    {
        List<Product> products = CreateProducts();

        Assert.True(LinqQueries.HasLowStock(products, 10));   // Apple has 100? no — Desk has 3
        Assert.False(LinqQueries.HasLowStock(products, 1));   // nothing below 1
    }

    // Helper for Test 4:
    private static Product? FindByName(List<Product> products, string name)
    {
        return LinqQueries.FindByName(products, name);
    }
}
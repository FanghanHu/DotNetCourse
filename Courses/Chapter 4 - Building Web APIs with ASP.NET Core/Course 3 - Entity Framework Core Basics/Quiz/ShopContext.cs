// ============================================================================
// YOUR TASK: finish the EF Core pieces below.
// ============================================================================
// Read `EfCoreTests.cs` for the exact expected behavior. You need to:
//   1. Complete the ShopContext (DbSet + constructor)
//   2. Implement the five query methods in ShopQueries
//
// When you think you're done, run:
//
//     dotnet test
//
// All six tests must pass. Good luck!
// ============================================================================

using Microsoft.EntityFrameworkCore;

namespace Quiz;

// ----------------------------------------------------------------------------
// TODO #1: Complete ShopContext:
//   - replace the stub DbSet with `public DbSet<Product> Products => Set<Product>();`
//   - replace the stub constructor with one taking DbContextOptions<ShopContext>
//     that passes it to `base(options)`
//
// The stubs below compile but do nothing useful — replace them.
// (Note: the test file constructs ShopContext with options, so the stub
// constructor below won't match until you fix TODO #1 — that compile
// error is intentional and is your first hint.)
// ----------------------------------------------------------------------------
public class ShopContext : DbContext
{
    // TODO: replace with a real DbSet<Product>.
    public DbSet<Product> Products { get; set; } = null!;

    // TODO: replace with a constructor taking DbContextOptions<ShopContext>
    // that passes it to base(options).
    public ShopContext()
    {
    }
}

// ----------------------------------------------------------------------------
// TODO #2: Implement CheapProducts(context, maxPrice):
//   return product NAMES priced at or below maxPrice, sorted by price
//   ascending. Use Where → OrderBy → Select → ToList.
// ----------------------------------------------------------------------------
public static class ShopQueries
{
    public static List<string> CheapProducts(ShopContext context, decimal maxPrice)
    {
        throw new NotImplementedException();
    }

    // ----------------------------------------------------------------------------
    // TODO #3: Implement TotalStock(context):
    //   return the sum of all product stock. Use Sum with a selector.
    // ----------------------------------------------------------------------------
    public static int TotalStock(ShopContext context)
    {
        throw new NotImplementedException();
    }

    // ----------------------------------------------------------------------------
    // TODO #4: Implement Restock(context, productId, amount):
    //   find the product by id, add `amount` to its Stock, call
    //   SaveChanges() to persist, and return the new stock.
    // ----------------------------------------------------------------------------
    public static int Restock(ShopContext context, int productId, int amount)
    {
        throw new NotImplementedException();
    }

    // ----------------------------------------------------------------------------
    // TODO #5: Implement RemoveProduct(context, productId):
    //   find the product by id; if missing return false; otherwise remove
    //   it, SaveChanges(), and return true.
    // ----------------------------------------------------------------------------
    public static bool RemoveProduct(ShopContext context, int productId)
    {
        throw new NotImplementedException();
    }

    // ----------------------------------------------------------------------------
    // TODO #6: Implement CountByCategory(context):
    //   return a Dictionary<string, int> mapping each category to its
    //   product count. Use GroupBy → ToDictionary.
    // ----------------------------------------------------------------------------
    public static Dictionary<string, int> CountByCategory(ShopContext context)
    {
        throw new NotImplementedException();
    }
}
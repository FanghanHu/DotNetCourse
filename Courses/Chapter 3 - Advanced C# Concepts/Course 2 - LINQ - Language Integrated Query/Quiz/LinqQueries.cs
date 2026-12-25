// ============================================================================
// YOUR TASK: implement the LINQ queries below.
// ============================================================================
// The `Product` record is given. Each method must be solved with LINQ
// method syntax (Where, Select, OrderBy, Sum, FirstOrDefault, Any, Take).
// Read `LinqQueriesTests.cs` for the exact expected behavior.
//
// When you think you're done, run:
//
//     dotnet test
//
// All six tests must pass. Good luck!
// ============================================================================

namespace Quiz;

// The shared data type — given.
public record Product(string Name, string Category, decimal Price, int Stock);

public static class LinqQueries
{
    // TODO #1: Return the NAMES of products priced at or below maxPrice.
    // Chain: Where → Select → ToList.
    public static List<string> CheapProducts(List<Product> products, decimal maxPrice)
    {
        throw new NotImplementedException();
    }

    // TODO #2: Return product NAMES sorted by Stock, lowest first.
    // Use OrderBy with a key selector, then Select the names.
    public static List<string> ByStock(List<Product> products)
    {
        throw new NotImplementedException();
    }

    // TODO #3: Return the total inventory value: sum of Price * Stock.
    // Use Sum with a selector (like JavaScript's reduce).
    public static decimal TotalValue(List<Product> products)
    {
        throw new NotImplementedException();
    }

    // TODO #4: Return the product whose Name matches (case-insensitive),
    // or null when there is no match — never throw. Use FirstOrDefault.
    public static Product? FindByName(List<Product> products, string name)
    {
        throw new NotImplementedException();
    }

    // TODO #5: Return the names of the `count` most expensive products in
    // `category`, most expensive first. Chain: Where → OrderByDescending →
    // Select → Take → ToList.
    public static List<string> TopExpensiveInCategory(List<Product> products, string category, int count)
    {
        throw new NotImplementedException();
    }

    // TODO #6: Return true when ANY product has stock strictly below
    // `threshold`. Use Any.
    public static bool HasLowStock(List<Product> products, int threshold)
    {
        throw new NotImplementedException();
    }
}
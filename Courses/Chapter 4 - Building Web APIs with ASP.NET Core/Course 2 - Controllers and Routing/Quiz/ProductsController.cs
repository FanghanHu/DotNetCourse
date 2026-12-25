// ============================================================================
// YOUR TASK: complete the ProductsController below.
// ============================================================================
// The controller class, attributes, and action signatures are given —
// your job is the action BODIES. Each action must return the correct
// result type so the HTTP status code is right:
//
//   Ok(value)          → 200 with a JSON body
//   Created(uri, value)→ 201 with a Location header
//   NotFound(value)    → 404
//   BadRequest(value)  → 400
//   NoContent()        → 204
//
// Read `ProductsControllerTests.cs` for the exact expected behavior.
//
// When you think you're done, run:
//
//     dotnet test
//
// All six tests must pass. Good luck!
// ============================================================================

using Microsoft.AspNetCore.Mvc;

namespace Quiz;

// ----------------------------------------------------------------------------
// The controller — attributes are given (that's the routing half of the
// course). Implement the marked action bodies.
// ----------------------------------------------------------------------------
[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    // The in-memory "database" — given.
    private static List<Product> products = new()
    {
        new Product { Id = 1, Name = "Laptop", Category = "Electronics", Price = 999.99m },
        new Product { Id = 2, Name = "Apple", Category = "Food", Price = 1.20m },
        new Product { Id = 3, Name = "Mouse", Category = "Electronics", Price = 24.99m }
    };

    private static int nextId = 4;

    public static void ResetStore()
    {
        products = new List<Product>
        {
            new Product { Id = 1, Name = "Laptop", Category = "Electronics", Price = 999.99m },
            new Product { Id = 2, Name = "Apple", Category = "Food", Price = 1.20m },
            new Product { Id = 3, Name = "Mouse", Category = "Electronics", Price = 24.99m }
        };
        nextId = 4;
    }

    // ----------------------------------------------------------------------------
    // TODO #1: Return all products, optionally filtered by `category`
    // (case-insensitive; null/empty means no filter).
    // ----------------------------------------------------------------------------
    [HttpGet]
    public ActionResult<IEnumerable<Product>> GetAll([FromQuery] string? category = null)
    {
        throw new NotImplementedException();
    }

    // ----------------------------------------------------------------------------
    // TODO #2: Return the product with `id`, or NotFound when missing.
    // ----------------------------------------------------------------------------
    [HttpGet("{id:int}")]
    public ActionResult<Product> GetById(int id)
    {
        throw new NotImplementedException();
    }

    // ----------------------------------------------------------------------------
    // TODO #3: Create a product from `request`:
    //   - blank Name → BadRequest(...)
    //   - otherwise assign the next id, add to the store, and return
    //     Created($"/api/products/{id}", product)
    //
    // (In a full app you'd use CreatedAtAction(nameof(GetById), ...) —
    // it produces the same 201 but builds the URL from the route table.
    // This unit test setup has no route table, so we use Created with an
    // explicit URI instead.)
    // ----------------------------------------------------------------------------
    [HttpPost]
    public ActionResult<Product> Create(NewProduct request)
    {
        throw new NotImplementedException();
    }

    // ----------------------------------------------------------------------------
    // TODO #4: Delete the product with `id`:
    //   - missing → NotFound(...)
    //   - found → remove and return NoContent()
    // ----------------------------------------------------------------------------
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        throw new NotImplementedException();
    }
}
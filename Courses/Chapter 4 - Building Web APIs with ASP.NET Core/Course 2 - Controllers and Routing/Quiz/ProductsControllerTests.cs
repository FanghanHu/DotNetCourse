// ============================================================================
// Chapter 4, Course 2 Quiz — Controllers and Routing
// ============================================================================
// This quiz tests CONTROLLER ACTIONS directly (no server needed). Each
// action returns an `ActionResult<T>`; the tests unwrap it to its
// underlying `IActionResult` and execute that against a fake HttpContext,
// checking the HTTP status code and body a client would see.
//
// Run `dotnet test` after each change to check your work.
// ============================================================================

using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace Quiz;

public class ProductsControllerTests
{
    // ----------------------------------------------------------------------------
    // Test helper: unwrap an ActionResult and execute its IActionResult.
    // ----------------------------------------------------------------------------
    private static async Task<(int StatusCode, string Body)> ExecuteAsync(IActionResult result)
    {
        DefaultHttpContext context = new();
        context.Response.Body = new MemoryStream();

        ServiceCollection services = new();
        services.AddLogging();
        services.AddProblemDetails();
        services.AddControllers();
        context.RequestServices = services.BuildServiceProvider();

        ActionContext actionContext = new()
        {
            HttpContext = context,
            RouteData = new RouteData()
        };

        if (result is ControllerBase controllerResult)
        {
            controllerResult.ControllerContext = new ControllerContext(actionContext);
        }

        await result.ExecuteResultAsync(new ActionContext(
            context,
            new RouteData(),
            new Microsoft.AspNetCore.Mvc.Abstractions.ActionDescriptor()));

        context.Response.Body.Position = 0;
        string body = await new StreamReader(context.Response.Body, Encoding.UTF8).ReadToEndAsync();
        return (context.Response.StatusCode, body);
    }

    // Generic overload for ActionResult<T> — unwraps via .Result:
    private static Task<(int StatusCode, string Body)> ExecuteAsync<T>(ActionResult<T> actionResult)
        => ExecuteAsync(actionResult.Result!);

    // ----------------------------------------------------------------------------
    // Test 1: GET all — 200 with the product list
    // ----------------------------------------------------------------------------
    [Fact]
    public async Task GetAll_ReturnsProducts()
    {
        ProductsController.ResetStore();

        (int status, string body) = await ExecuteAsync(new ProductsController().GetAll());

        Assert.Equal(200, status);
        Assert.Contains("Laptop", body);
        Assert.Contains("Mouse", body);
    }

    // ----------------------------------------------------------------------------
    // Test 2: GET by id — 200 when found, 404 when not
    // ----------------------------------------------------------------------------
    [Fact]
    public async Task GetById_FoundAndNotFound()
    {
        ProductsController.ResetStore();
        ProductsController controller = new();

        (int foundStatus, string foundBody) = await ExecuteAsync(controller.GetById(1));
        Assert.Equal(200, foundStatus);
        Assert.Contains("Laptop", foundBody);

        (int missingStatus, _) = await ExecuteAsync(controller.GetById(999));
        Assert.Equal(404, missingStatus);
    }

    // ----------------------------------------------------------------------------
    // Test 3: POST — 201 Created with the new product
    // ----------------------------------------------------------------------------
    [Fact]
    public async Task Create_AddsProductAndReturns201()
    {
        ProductsController.ResetStore();

        (int status, string body) = await ExecuteAsync(
            new ProductsController().Create(new NewProduct("Keyboard", "Electronics", 49.99m)));

        Assert.Equal(201, status);
        Assert.Contains("Keyboard", body);
    }

    // ----------------------------------------------------------------------------
    // Test 4: POST validation — missing name is a 400
    // ----------------------------------------------------------------------------
    [Fact]
    public async Task Create_RejectsMissingName()
    {
        ProductsController.ResetStore();

        (int status, _) = await ExecuteAsync(
            new ProductsController().Create(new NewProduct("", "Electronics", 9.99m)));

        Assert.Equal(400, status);
    }

    // ----------------------------------------------------------------------------
    // Test 5: DELETE — 204 when removed, 404 when missing
    // ----------------------------------------------------------------------------
    [Fact]
    public async Task Delete_RemovesAndReturns204()
    {
        ProductsController.ResetStore();
        ProductsController controller = new();

        (int removedStatus, _) = await ExecuteAsync(controller.Delete(1));
        Assert.Equal(204, removedStatus);

        (int missingStatus, _) = await ExecuteAsync(controller.Delete(1));
        Assert.Equal(404, missingStatus);
    }

    // ----------------------------------------------------------------------------
    // Test 6: Query filtering — ?category= filters the list
    // ----------------------------------------------------------------------------
    [Fact]
    public async Task GetAll_FiltersByCategory()
    {
        ProductsController.ResetStore();

        (int status, string body) = await ExecuteAsync(
            new ProductsController().GetAll("Food"));

        Assert.Equal(200, status);
        Assert.Contains("Apple", body);
        Assert.DoesNotContain("Laptop", body);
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
}

public record NewProduct(string Name, string Category, decimal Price);
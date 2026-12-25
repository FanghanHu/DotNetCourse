// ============================================================================
// Chapter 4, Course 1 Quiz — Your First Minimal API
// ============================================================================
// This quiz tests ENDPOINT HANDLERS directly (no HTTP server needed —
// fast and reliable). Each handler is a plain method that takes request
// data and returns an `IResult`. Your job: make the responses correct.
//
// The tests check HTTP STATUS CODES (200/201/204/400/404) by executing
// each IResult against a fake HTTP context — the same way a real server
// would. That keeps the tests focused on behavior, not implementation.
//
// Run `dotnet test` after each change to check your work.
// ============================================================================

using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging.Abstractions;

namespace Quiz;

public class MinimalApiTests
{
    // ----------------------------------------------------------------------------
    // Test helper: execute an IResult and capture its status code + body.
    // ----------------------------------------------------------------------------
    private static async Task<(int StatusCode, string Body)> ExecuteAsync(IResult result)
    {
        DefaultHttpContext context = new();
        context.Response.Body = new MemoryStream();

        // Minimal API results resolve services (loggers, form providers, ...)
        // from the request's service provider — give the fake context a
        // minimal one so ExecuteAsync works outside a real server.
        ServiceCollection services = new();
        services.AddLogging();
        services.AddProblemDetails();
        context.RequestServices = services.BuildServiceProvider();

        await result.ExecuteAsync(context);

        context.Response.Body.Position = 0;
        string body = await new StreamReader(context.Response.Body, Encoding.UTF8).ReadToEndAsync();
        return (context.Response.StatusCode, body);
    }

    // ----------------------------------------------------------------------------
    // Test 1: GET all — returns 200 with the full list
    // ----------------------------------------------------------------------------
    [Fact]
    public async Task GetBooks_ReturnsAllBooks()
    {
        (int status, string body) = await ExecuteAsync(MinimalApiEndpoints.GetBooks());

        Assert.Equal(200, status);
        Assert.Contains("Pragmatic", body);
        Assert.Contains("Refactoring", body);
        Assert.Contains("Clean Code", body);
    }

    // ----------------------------------------------------------------------------
    // Test 2: GET by id — 200 when found, 404 when not
    // ----------------------------------------------------------------------------
    [Fact]
    public async Task GetBook_FoundAndNotFound()
    {
        (int foundStatus, string foundBody) = await ExecuteAsync(MinimalApiEndpoints.GetBook(2));
        Assert.Equal(200, foundStatus);
        Assert.Contains("Refactoring", foundBody);

        (int missingStatus, _) = await ExecuteAsync(MinimalApiEndpoints.GetBook(999));
        Assert.Equal(404, missingStatus);
    }

    // ----------------------------------------------------------------------------
    // Test 3: POST — creates a book and returns 201 Created
    // ----------------------------------------------------------------------------
    [Fact]
    public async Task CreateBook_AddsAndReturnsCreated()
    {
        MinimalApiEndpoints.ResetStore();   // start from a clean slate

        (int status, string body) = await ExecuteAsync(
            MinimalApiEndpoints.CreateBook(new NewBook("Dune", "Herbert")));

        Assert.Equal(201, status);
        Assert.Contains("Dune", body);

        // The store must now contain 4 books:
        (int listStatus, string listBody) = await ExecuteAsync(MinimalApiEndpoints.GetBooks());
        Assert.Equal(200, listStatus);
        Assert.Contains("Dune", listBody);
    }

    // ----------------------------------------------------------------------------
    // Test 4: POST validation — empty title is a 400
    // ----------------------------------------------------------------------------
    [Fact]
    public async Task CreateBook_RejectsEmptyTitle()
    {
        MinimalApiEndpoints.ResetStore();

        (int status, _) = await ExecuteAsync(
            MinimalApiEndpoints.CreateBook(new NewBook("", "Nobody")));

        Assert.Equal(400, status);
    }

    // ----------------------------------------------------------------------------
    // Test 5: DELETE — 204 when removed, 404 when missing
    // ----------------------------------------------------------------------------
    [Fact]
    public async Task DeleteBook_RemovesAndReturnsNoContent()
    {
        MinimalApiEndpoints.ResetStore();

        (int removedStatus, _) = await ExecuteAsync(MinimalApiEndpoints.DeleteBook(1));
        Assert.Equal(204, removedStatus);

        (int missingStatus, _) = await ExecuteAsync(MinimalApiEndpoints.DeleteBook(1));
        Assert.Equal(404, missingStatus);
    }

    // ----------------------------------------------------------------------------
    // Test 6: Query string filtering
    // ----------------------------------------------------------------------------
    [Fact]
    public async Task SearchBooks_FiltersByAuthor()
    {
        (int status, string body) = await ExecuteAsync(MinimalApiEndpoints.SearchBooks("fowler"));
        Assert.Equal(200, status);
        Assert.Contains("Refactoring", body);
        Assert.DoesNotContain("Clean Code", body);

        (int badStatus, _) = await ExecuteAsync(MinimalApiEndpoints.SearchBooks(""));
        Assert.Equal(400, badStatus);
    }
}

// ----------------------------------------------------------------------------
// Shared types — given.
// ----------------------------------------------------------------------------
public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Author { get; set; } = "";

    public Book(int id, string title, string author)
    {
        Id = id;
        Title = title;
        Author = author;
    }
}

public record NewBook(string Title, string? Author);
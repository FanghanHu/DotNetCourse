// ============================================================================
// YOUR TASK: implement the endpoint handlers below.
// ============================================================================
// In a real Minimal API you'd write `app.MapGet("/books", GetBooks)` —
// here the handlers are plain methods so the tests can call them directly
// without starting a server. Each must return the correct `IResult`:
//
//   Results.Ok(value)        → 200 with a JSON body
//   Results.Created(uri, v)  → 201 with a Location header
//   Results.NotFound(value)  → 404
//   Results.BadRequest(value)→ 400
//   Results.NoContent()      → 204
//
// Read `MinimalApiTests.cs` for the exact expected behavior.
//
// When you think you're done, run:
//
//     dotnet test
//
// All six tests must pass. Good luck!
// ============================================================================

namespace Quiz;

public static class MinimalApiEndpoints
{
    // The in-memory "database" — given.
    private static List<Book> books = new()
    {
        new Book(1, "The Pragmatic Programmer", "Hunter"),
        new Book(2, "Refactoring", "Fowler"),
        new Book(3, "Clean Code", "Martin")
    };

    private static int nextId = 4;   // used by CreateBook (TODO #3)

    // Restores the store to its initial state — used by tests that mutate.
    public static void ResetStore()
    {
        books = new List<Book>
        {
            new Book(1, "The Pragmatic Programmer", "Hunter"),
            new Book(2, "Refactoring", "Fowler"),
            new Book(3, "Clean Code", "Martin")
        };
        nextId = 4;
    }

    // ----------------------------------------------------------------------------
    // TODO #1: Return ALL books.
    // In a real app: app.MapGet("/books", GetBooks);
    // ----------------------------------------------------------------------------
    public static IResult GetBooks()
    {
        throw new NotImplementedException();
    }

    // ----------------------------------------------------------------------------
    // TODO #2: Return the book with `id`, or NotFound when it doesn't exist.
    // In a real app: app.MapGet("/books/{id:int}", GetBook);
    // ----------------------------------------------------------------------------
    public static IResult GetBook(int id)
    {
        throw new NotImplementedException();
    }

    // ----------------------------------------------------------------------------
    // TODO #3: Create a book from `request`:
    //   - blank/whitespace Title → Results.BadRequest(...)
    //   - otherwise: assign the next id, add to the store, increment nextId,
    //     and return Results.Created($"/books/{id}", book)
    // In a real app: app.MapPost("/books", CreateBook);
    // ----------------------------------------------------------------------------
    public static IResult CreateBook(NewBook request)
    {
        throw new NotImplementedException();
    }

    // ----------------------------------------------------------------------------
    // TODO #4: Delete the book with `id`:
    //   - missing → Results.NotFound(...)
    //   - found → remove it and return Results.NoContent()
    // In a real app: app.MapDelete("/books/{id:int}", DeleteBook);
    // ----------------------------------------------------------------------------
    public static IResult DeleteBook(int id)
    {
        throw new NotImplementedException();
    }

    // ----------------------------------------------------------------------------
    // TODO #5: Return books whose Author contains `author`
    // (case-insensitive). Empty or null `author` → Results.BadRequest(...).
    // In a real app: app.MapGet("/books/search", SearchBooks);
    // ----------------------------------------------------------------------------
    public static IResult SearchBooks(string? author)
    {
        throw new NotImplementedException();
    }
}
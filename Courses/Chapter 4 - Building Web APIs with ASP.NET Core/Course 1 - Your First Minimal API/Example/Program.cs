// ============================================================================
// Chapter 4, Course 1 — Your First Minimal API
// ============================================================================
// If you've built Express apps, this will feel like home:
//
//   Express.js                          ASP.NET Core Minimal API
//   --------------                      ------------------------
//   const app = express();              var app = WebApplication.CreateBuilder().Build();
//   app.get('/', (req, res) =>          app.MapGet("/", () =>
//     res.json({ msg: 'hi' }));           Results.Ok(new { msg = "hi" }));
//   app.listen(3000);                   app.Run();
//
// Differences that matter:
//   1. Routes are registered with MapGet/MapPost/... instead of app.get/post
//   2. Handlers RETURN values (serialized to JSON) instead of calling res.json
//   3. Dependency injection is built in (Course 4 goes deep)
//   4. Everything is compiled and type-checked — no runtime "req.body is
//      undefined" surprises
//
// Run with `dotnet run`, then try the endpoints with curl or a browser.
// The app listens on a random localhost port printed at startup; for
// predictable testing it uses the launch settings in Properties/launchSettings.json
// (usually http://localhost:5000 — check the console output).
// ============================================================================

var builder = WebApplication.CreateBuilder(args);

// ----------------------------------------------------------------------------
// Concept #1: Building the app
// ----------------------------------------------------------------------------
// `WebApplication.CreateBuilder` sets up configuration, logging, and
// services — like `express()` plus a config loader in one call.
// `builder.Build()` creates the app; `app.Run()` starts listening and
// BLOCKS (like app.listen, but the server owns the thread pool).
var app = builder.Build();

// ----------------------------------------------------------------------------
// The data "database": an in-memory list.
// real apps use a database (Chapter 4, Course 3 — EF Core).
// ----------------------------------------------------------------------------
List<Book> books = new()
{
    new Book(1, "The Pragmatic Programmer", "Hunter"),
    new Book(2, "Refactoring", "Fowler"),
    new Book(3, "Clean Code", "Martin")
};
int nextId = 4;

// ----------------------------------------------------------------------------
// Concept #2: A simple GET endpoint
// ----------------------------------------------------------------------------
// Express:  app.get('/books', (req, res) => res.json(books));
//
// The lambda returns the list; ASP.NET Core serializes it to JSON
// automatically (like res.json, but declarative).
app.MapGet("/books", () => Results.Ok(books));

// ----------------------------------------------------------------------------
// Concept #3: Route parameters
// ----------------------------------------------------------------------------
// Express:  app.get('/books/:id', (req, res) => { ... req.params.id ... });
//
// C#: the route template {id} becomes a PARAMETER of the handler. The
// binder converts "2" (string) to int for you — if conversion fails you
// get a 400 automatically.
app.MapGet("/books/{id:int}", (int id) =>
{
    // LINQ FirstOrDefault ≈ Array.find — null when nothing matches:
    Book? book = books.FirstOrDefault(b => b.Id == id);

    // Results.NotFound() ≈ res.status(404).json({ error: '...' })
    return book is not null
        ? Results.Ok(book)
        : Results.NotFound(new { error = $"Book {id} not found" });
});

// ----------------------------------------------------------------------------
// Concept #4: Query strings
// ----------------------------------------------------------------------------
// Express:  app.get('/books', (req, res) => { req.query.author })
//
// C#: add a parameter with a default — the binder fills it from the query
// string (?author=Fowler). Null when absent.
app.MapGet("/books/search", (string? author) =>
{
    if (string.IsNullOrEmpty(author))
    {
        return Results.BadRequest(new { error = "Provide ?author=..." });
    }

    List<Book> matches = books
        .Where(b => b.Author.Contains(author, StringComparison.OrdinalIgnoreCase))
        .ToList();

    return matches.Count > 0 ? Results.Ok(matches) : Results.NotFound();
});

// ----------------------------------------------------------------------------
// Concept #5: POST with a JSON body
// ----------------------------------------------------------------------------
// Express:  app.post('/books', (req, res) => { const book = req.body; ... });
//
// C#: the handler parameter of a complex type (class/record) is bound from
// the request JSON body AUTOMATICALLY — no req.body parsing. Validation
// errors become 400s for free.
app.MapPost("/books", (NewBook request) =>
{
    if (string.IsNullOrWhiteSpace(request.Title))
    {
        return Results.BadRequest(new { error = "Title is required" });
    }

    Book book = new(nextId, request.Title, request.Author ?? "Unknown");
    books.Add(book);
    nextId++;

    // 201 Created + a Location header ≈ res.status(201).json(book)
    return Results.Created($"/books/{book.Id}", book);
});

// ----------------------------------------------------------------------------
// Concept #6: PUT and DELETE
// ----------------------------------------------------------------------------
app.MapPut("/books/{id:int}", (int id, NewBook request) =>
{
    Book? book = books.FirstOrDefault(b => b.Id == id);
    if (book is null)
    {
        return Results.NotFound(new { error = $"Book {id} not found" });
    }

    book.Title = request.Title;
    book.Author = request.Author ?? book.Author;
    return Results.Ok(book);
});

app.MapDelete("/books/{id:int}", (int id) =>
{
    Book? book = books.FirstOrDefault(b => b.Id == id);
    if (book is null)
    {
        return Results.NotFound(new { error = $"Book {id} not found" });
    }

    books.Remove(book);
    return Results.NoContent();   // 204 — like res.status(204).send()
});

// ----------------------------------------------------------------------------
// Concept #7: Try it!
// ----------------------------------------------------------------------------
// With the app running, from another terminal:
//
//   curl http://localhost:5000/books
//   curl http://localhost:5000/books/1
//   curl "http://localhost:5000/books/search?author=fowler"
//   curl -X POST http://localhost:5000/books -H "Content-Type: application/json" -d "{\"title\":\"Dune\",\"author\":\"Herbert\"}"
//   curl -X DELETE http://localhost:5000/books/3
//
// (Use the port printed in the console if 5000 isn't it.)
// ----------------------------------------------------------------------------

// Start listening and block — the C# equivalent of app.listen(3000).
// Without this line, the program would define endpoints and exit.
app.Run();

// ----------------------------------------------------------------------------
// Recap
// ----------------------------------------------------------------------------
//   - MapGet/MapPost/MapPut/MapDelete ≈ app.get/post/put/delete
//   - Return values (Results.Ok/Created/NotFound/...) ≈ res.json/status().json()
//   - Route params and JSON bodies bind to handler parameters automatically
//   - Type safety: bad input → 400 before your code even runs
//
// Next up: Course 2 — Controllers and Routing (the "big app" pattern).
// ============================================================================
// Types used by the endpoints (after top-level statements)
// ============================================================================

// The Book type: a plain CLASS with settable properties.
// (A positional `record` would have init-only properties, which can't be
// updated by the PUT endpoint — a nice illustration of when records are
// the wrong tool. Chapter 2, Course 4 covered the trade-off.)
public class Book
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Author { get; set; }

    public Book(int id, string title, string author)
    {
        Id = id;
        Title = title;
        Author = author;
    }
}

// The shape clients POST/PUT — a separate type from Book so clients can't
// set the Id (defense against mass-assignment bugs, a real-world concern).
public record NewBook(string Title, string? Author);
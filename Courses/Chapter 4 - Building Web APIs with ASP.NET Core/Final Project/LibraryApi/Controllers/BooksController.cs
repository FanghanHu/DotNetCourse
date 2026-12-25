// ============================================================================
// Chapter 4 Final Project — Controllers/BooksController.cs
// ============================================================================
// The full CRUD + search API for books. Every action receives the
// LibraryContext through constructor injection (scoped lifetime — one
// per request), demonstrating DI + EF Core + controllers together.
// ============================================================================

using LibraryApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    // ----------------------------------------------------------------------------
    // Constructor injection: the container creates the context per request.
    // ----------------------------------------------------------------------------
    private readonly LibraryContext db;
    private readonly ILogger<BooksController> logger;

    public BooksController(LibraryContext db, ILogger<BooksController> logger)
    {
        this.db = db;
        this.logger = logger;
    }

    // ----------------------------------------------------------------------------
    // GET /api/books — list all, with optional ?genre= and ?author= filters
    // ----------------------------------------------------------------------------
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Book>>> GetBooks(
        [FromQuery] Genre? genre = null,
        [FromQuery] string? author = null)
    {
        // Start with the full set, then narrow with LINQ — EF Core
        // translates the whole chain to a single SQL query.
        IQueryable<Book> query = db.Books.AsQueryable();

        if (genre.HasValue)
        {
            query = query.Where(b => b.Genre == genre.Value);
        }

        if (!string.IsNullOrWhiteSpace(author))
        {
            query = query.Where(b => b.Author.Contains(author, StringComparison.OrdinalIgnoreCase));
        }

        List<Book> books = await query
            .OrderBy(b => b.Title)
            .ToListAsync();   // async: doesn't block the thread while SQL runs

        logger.LogInformation("Listed {Count} books", books.Count);
        return Ok(books);
    }

    // ----------------------------------------------------------------------------
    // GET /api/books/{id}
    // ----------------------------------------------------------------------------
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Book>> GetBook(int id)
    {
        // FindAsync checks the primary key — efficient and idiomatic:
        Book? book = await db.Books.FindAsync(id);

        if (book is null)
        {
            return NotFound(new { error = $"Book {id} not found" });
        }

        return Ok(book);
    }

    // ----------------------------------------------------------------------------
    // POST /api/books
    // ----------------------------------------------------------------------------
    [HttpPost]
    public async Task<ActionResult<Book>> CreateBook(NewBook request)
    {
        // Validation: return 400 with details instead of letting bad data
        // hit the database (the unique ISBN index would throw otherwise).
        if (string.IsNullOrWhiteSpace(request.Title) || string.IsNullOrWhiteSpace(request.Author))
        {
            return BadRequest(new { error = "Title and author are required" });
        }

        if (await db.Books.AnyAsync(b => b.ISBN == request.ISBN))
        {
            return BadRequest(new { error = $"ISBN {request.ISBN} already exists" });
        }

        Book book = new()
        {
            Title = request.Title.Trim(),
            Author = request.Author.Trim(),
            ISBN = request.ISBN.Trim(),
            PublishedYear = request.PublishedYear,
            Genre = request.Genre
        };

        db.Books.Add(book);
        await db.SaveChangesAsync();   // INSERT — Id assigned by the database

        logger.LogInformation("Created book {Id}: {Title}", book.Id, book.Title);

        // 201 + Location header pointing at the new resource:
        return CreatedAtAction(nameof(GetBook), new { id = book.Id }, book);
    }

    // ----------------------------------------------------------------------------
    // PUT /api/books/{id}
    // ----------------------------------------------------------------------------
    [HttpPut("{id:int}")]
    public async Task<ActionResult<Book>> UpdateBook(int id, UpdateBook request)
    {
        Book? book = await db.Books.FindAsync(id);
        if (book is null)
        {
            return NotFound(new { error = $"Book {id} not found" });
        }

        if (string.IsNullOrWhiteSpace(request.Title))
        {
            return BadRequest(new { error = "Title is required" });
        }

        // EF Core tracks the changes; SaveChanges issues the UPDATE:
        book.Title = request.Title.Trim();
        book.Author = request.Author.Trim();
        book.PublishedYear = request.PublishedYear;
        book.Genre = request.Genre;

        await db.SaveChangesAsync();
        return Ok(book);
    }

    // ----------------------------------------------------------------------------
    // DELETE /api/books/{id}
    // ----------------------------------------------------------------------------
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteBook(int id)
    {
        Book? book = await db.Books.FindAsync(id);
        if (book is null)
        {
            return NotFound(new { error = $"Book {id} not found" });
        }

        db.Books.Remove(book);
        await db.SaveChangesAsync();   // DELETE

        logger.LogInformation("Deleted book {Id}", id);
        return NoContent();   // 204
    }

    // ----------------------------------------------------------------------------
    // GET /api/books/search?q=... — searches title and author
    // ----------------------------------------------------------------------------
    [HttpGet("search")]
    public async Task<ActionResult<IEnumerable<Book>>> Search([FromQuery] string q)
    {
        if (string.IsNullOrWhiteSpace(q))
        {
            return BadRequest(new { error = "Provide ?q=..." });
        }

        // EF Core translates Contains to SQL LIKE '%q%' — case-insensitive
        // with the default SQLite collation.
        List<Book> matches = await db.Books
            .Where(b => b.Title.Contains(q) || b.Author.Contains(q))
            .OrderBy(b => b.Title)
            .ToListAsync();

        return Ok(matches);
    }
}

// ----------------------------------------------------------------------------
// Request DTOs — separate from the entity so clients can't set Id, and
// validation stays explicit.
// ----------------------------------------------------------------------------
public record NewBook(string Title, string Author, string ISBN, int PublishedYear, Genre Genre);

public record UpdateBook(string Title, string Author, int PublishedYear, Genre Genre);
// ============================================================================
// Chapter 4 Final Project — Library API Integration Tests
// ============================================================================
// This is the FINAL PROJECT for Chapter 4. The LibraryApi project is a
// COMPLETE, WORKING reference implementation of the requirements — your
// job is to READ it and make these integration tests pass.
//
// The tests start the real API in-process (WebApplicationFactory), send
// real HTTP requests to it, and check the responses. This is how real
// ASP.NET Core projects test their endpoints — see:
// https://learn.microsoft.com/en-us/aspnet/core/test/integration-tests
//
// Run the tests with:
//     dotnet test
//
// Study these files while the tests run:
//   - Program.cs                  — DI registration + middleware pipeline
//   - Controllers/BooksController — the CRUD + search endpoints
//   - Models/                     — the Book entity and DbContext
//   - Middleware/                 — custom request-logging middleware
//
// ============================================================================

using System.Net;
using System.Net.Http.Json;
using LibraryApi.Models;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace LibraryApi.Tests;

// ----------------------------------------------------------------------------
// The test harness: starts the real LibraryApi app in memory.
//
// Each test class gets a FRESH SQLite database (unique file name), so tests
// can't interfere with each other. The seeded books from LibraryContext's
// HasData are present in every test.
//
// Content root: WebApplicationFactory locates the app's content root by
// searching upward from the test output for a .sln/.slnx file, then
// appending the app's assembly name. LibraryApiFinalProject.slnx (one level
// up, in the Final Project folder) anchors that search — that's why it
// lives there and references LibraryApi/LibraryApi.csproj.
// ----------------------------------------------------------------------------
public class ApiFixture : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(Microsoft.AspNetCore.Hosting.IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            // Replace the file-based SQLite database with a unique temp
            // file per test run, so tests never share state.
            ServiceDescriptor descriptor = services.Single(
                d => d.ServiceType == typeof(DbContextOptions<LibraryContext>));
            services.Remove(descriptor);
            string dbPath = Path.Combine(Path.GetTempPath(), $"library-tests-{Guid.NewGuid():N}.db");
            services.AddDbContext<LibraryContext>(o => o.UseSqlite($"Data Source={dbPath}"));
        });
    }
}

public class BooksApiTests : IClassFixture<ApiFixture>
{
    private readonly ApiFixture _fixture;

    public BooksApiTests(ApiFixture fixture)
    {
        _fixture = fixture;
    }

    private HttpClient CreateClient() => _fixture.CreateClient();

    // ----------------------------------------------------------------------------
    // Test 1: GET /api/books — the seed data is there
    // ----------------------------------------------------------------------------
    [Fact]
    public async Task GetBooks_ReturnsSeededBooks()
    {
        HttpClient client = CreateClient();

        HttpResponseMessage response = await client.GetAsync("/api/books");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        List<Book>? books = await response.Content.ReadFromJsonAsync<List<Book>>();
        Assert.NotNull(books);
        Assert.Equal(7, books.Count);   // the 7 HasData seed books
    }

    // ----------------------------------------------------------------------------
    // Test 2: GET /api/books?genre=... — filtering with query parameters
    // ----------------------------------------------------------------------------
    [Fact]
    public async Task GetBooks_FiltersByGenre()
    {
        HttpClient client = CreateClient();

        HttpResponseMessage response = await client.GetAsync("/api/books?genre=Fiction");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        List<Book>? books = await response.Content.ReadFromJsonAsync<List<Book>>();
        Assert.NotNull(books);
        Assert.NotEmpty(books);
        Assert.All(books, b => Assert.Equal(Genre.Fiction, b.Genre));
    }

    // ----------------------------------------------------------------------------
    // Test 3: GET /api/books/{id} — found and not-found cases
    // ----------------------------------------------------------------------------
    [Fact]
    public async Task GetBook_ReturnsBookOr404()
    {
        HttpClient client = CreateClient();

        // Seeded book id 3 is "Dune"
        HttpResponseMessage found = await client.GetAsync("/api/books/3");
        Assert.Equal(HttpStatusCode.OK, found.StatusCode);
        Book? book = await found.Content.ReadFromJsonAsync<Book>();
        Assert.NotNull(book);
        Assert.Equal("Dune", book.Title);

        // Missing id → 404
        HttpResponseMessage missing = await client.GetAsync("/api/books/9999");
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    // ----------------------------------------------------------------------------
    // Test 4: POST /api/books — create, validate, duplicate ISBN
    // ----------------------------------------------------------------------------
    [Fact]
    public async Task CreateBook_AddsBookAndValidatesInput()
    {
        HttpClient client = CreateClient();

        // Valid create → 201 + the created book
        HttpResponseMessage created = await client.PostAsJsonAsync("/api/books", new
        {
            title = "The Hobbit",
            author = "J.R.R. Tolkien",
            isbn = "978-0547928227",
            publishedYear = 1937,
            genre = Genre.Fiction
        });
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Book? newBook = await created.Content.ReadFromJsonAsync<Book>();
        Assert.NotNull(newBook);
        Assert.True(newBook.Id > 0);

        // The new book is retrievable
        HttpResponseMessage fetched = await client.GetAsync($"/api/books/{newBook.Id}");
        Assert.Equal(HttpStatusCode.OK, fetched.StatusCode);

        // Missing title → 400
        HttpResponseMessage badRequest = await client.PostAsJsonAsync("/api/books", new
        {
            title = "",
            author = "Nobody",
            isbn = "123",
            publishedYear = 2000,
            genre = Genre.Science
        });
        Assert.Equal(HttpStatusCode.BadRequest, badRequest.StatusCode);

        // Duplicate ISBN → 400
        HttpResponseMessage duplicate = await client.PostAsJsonAsync("/api/books", new
        {
            title = "Another Book",
            author = "Someone",
            isbn = "978-0547928227",
            publishedYear = 2020,
            genre = Genre.History
        });
        Assert.Equal(HttpStatusCode.BadRequest, duplicate.StatusCode);
    }

    // ----------------------------------------------------------------------------
    // Test 5: PUT /api/books/{id} — update and 404
    // ----------------------------------------------------------------------------
    [Fact]
    public async Task UpdateBook_ChangesBookOr404()
    {
        HttpClient client = CreateClient();

        HttpResponseMessage updated = await client.PutAsJsonAsync("/api/books/1", new
        {
            title = "The Pragmatic Programmer, 20th Anniversary Edition",
            author = "Hunter & Beece",
            publishedYear = 2019,
            genre = Genre.NonFiction
        });
        Assert.Equal(HttpStatusCode.OK, updated.StatusCode);

        HttpResponseMessage fetched = await client.GetAsync("/api/books/1");
        Book? book = await fetched.Content.ReadFromJsonAsync<Book>();
        Assert.NotNull(book);
        Assert.Contains("20th Anniversary", book.Title);

        // Missing id → 404
        HttpResponseMessage missing = await client.PutAsJsonAsync("/api/books/9999", new
        {
            title = "Ghost",
            author = "Nobody",
            publishedYear = 2020,
            genre = Genre.Science
        });
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    // ----------------------------------------------------------------------------
    // Test 6: DELETE /api/books/{id} — delete and 404
    // ----------------------------------------------------------------------------
    [Fact]
    public async Task DeleteBook_RemovesBookOr404()
    {
        HttpClient client = CreateClient();

        HttpResponseMessage deleted = await client.DeleteAsync("/api/books/7");
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);   // 204

        HttpResponseMessage gone = await client.GetAsync("/api/books/7");
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);

        // Deleting again → 404
        HttpResponseMessage twice = await client.DeleteAsync("/api/books/7");
        Assert.Equal(HttpStatusCode.NotFound, twice.StatusCode);
    }

    // ----------------------------------------------------------------------------
    // Test 7: GET /api/books/search?q=... — search title and author
    // ----------------------------------------------------------------------------
    [Fact]
    public async Task Search_FindsBooksByTitleAndAuthor()
    {
        HttpClient client = CreateClient();

        // Search by title
        HttpResponseMessage byTitle = await client.GetAsync("/api/books/search?q=Dune");
        Assert.Equal(HttpStatusCode.OK, byTitle.StatusCode);
        List<Book>? titleMatches = await byTitle.Content.ReadFromJsonAsync<List<Book>>();
        Assert.NotNull(titleMatches);
        Assert.Contains(titleMatches, b => b.Title == "Dune");

        // Search by author (seeded author "Frank Herbert")
        HttpResponseMessage byAuthor = await client.GetAsync("/api/books/search?q=Herbert");
        List<Book>? authorMatches = await byAuthor.Content.ReadFromJsonAsync<List<Book>>();
        Assert.NotNull(authorMatches);
        Assert.NotEmpty(authorMatches);

        // No ?q= → 400
        HttpResponseMessage missingQuery = await client.GetAsync("/api/books/search");
        Assert.Equal(HttpStatusCode.BadRequest, missingQuery.StatusCode);
    }
}
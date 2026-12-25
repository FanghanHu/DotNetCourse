// ============================================================================
// Chapter 4 Final Project — Library API (Program.cs)
// ============================================================================
// Wires everything together:
//   - EF Core + SQLite (file-based, fully offline)
//   - DI: LibraryContext registered as SCOPED (one per request)
//   - Controllers with attribute routing
//   - Custom request-logging middleware
//   - Seed data applied on startup (EnsureCreated + HasData)
//
// Run with `dotnet run`, then try:
//   curl http://localhost:5199/api/books
//   curl "http://localhost:5199/api/books?genre=Fiction"
//   curl "http://localhost:5199/api/books/search?q=dune"
// ============================================================================

using LibraryApi.Middleware;
using LibraryApi.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ----------------------------------------------------------------------------
// Concept: DI registration
// ----------------------------------------------------------------------------
// AddDbContext registers LibraryContext with a SCOPED lifetime — the
// recommended pattern: one context per request, disposed automatically.
// The SQLite file lives next to the executable (offline, no server).
builder.Services.AddDbContext<LibraryContext>(options =>
    options.UseSqlite($"Data Source={Path.Combine(AppContext.BaseDirectory, "library.db")}"));

builder.Services.AddControllers();

var app = builder.Build();

// ----------------------------------------------------------------------------
// Concept: Seed data on startup
// ----------------------------------------------------------------------------
// EnsureCreated creates the database + tables + seed rows (from
// OnModelCreating's HasData) if the file doesn't exist yet. Real
// projects use migrations (`dotnet ef migrations add`) instead.
using (IServiceScope scope = app.Services.CreateScope())
{
    LibraryContext db = scope.ServiceProvider.GetRequiredService<LibraryContext>();
    db.Database.EnsureCreated();
}

// ----------------------------------------------------------------------------
// Concept: Middleware pipeline
// ----------------------------------------------------------------------------
app.UseRequestLogging();   // logs every request + duration
app.MapControllers();      // dispatches to BooksController

app.Run();
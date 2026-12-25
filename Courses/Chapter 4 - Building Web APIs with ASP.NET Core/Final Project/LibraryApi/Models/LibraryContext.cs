// ============================================================================
// Chapter 4 Final Project — Models/LibraryContext.cs
// ============================================================================
// The DbContext: EF Core's session object. Registered with the DI
// container in Program.cs (scoped lifetime — one per request, the
// recommended pattern for DbContexts).
//
// Compare: `new PrismaClient()` or a TypeORM DataSource — but here the
// framework manages creation and disposal for you.
// ============================================================================

using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Models;

public class LibraryContext : DbContext
{
    // One DbSet per table:
    public DbSet<Book> Books => Set<Book>();

    public LibraryContext(DbContextOptions<LibraryContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Fluent API configuration (the code-based alternative to
        // attributes). Here: ISBN must be unique across the table.
        modelBuilder.Entity<Book>()
            .HasIndex(b => b.ISBN)
            .IsUnique();

        // Seed data — inserted when the database is created.
        // Like Prisma's seed script, but part of the model.
        modelBuilder.Entity<Book>().HasData(
            new Book { Id = 1, Title = "The Pragmatic Programmer", Author = "Hunter & Beece", ISBN = "978-0135957059", PublishedYear = 2019, Genre = Genre.NonFiction },
            new Book { Id = 2, Title = "Clean Code", Author = "Robert Martin", ISBN = "978-0132350884", PublishedYear = 2008, Genre = Genre.NonFiction },
            new Book { Id = 3, Title = "Dune", Author = "Frank Herbert", ISBN = "978-0441172719", PublishedYear = 1990, Genre = Genre.Fiction },
            new Book { Id = 4, Title = "A Brief History of Time", Author = "Stephen Hawking", ISBN = "978-0553380163", PublishedYear = 1988, Genre = Genre.Science },
            new Book { Id = 5, Title = "The Diary of a Young Girl", Author = "Anne Frank", ISBN = "978-0553296983", PublishedYear = 1947, Genre = Genre.Biography },
            new Book { Id = 6, Title = "Sapiens", Author = "Yuval Noah Harari", ISBN = "978-0062316097", PublishedYear = 2015, Genre = Genre.History },
            new Book { Id = 7, Title = "Neuromancer", Author = "William Gibson", ISBN = "978-0441569526", PublishedYear = 1984, Genre = Genre.Fiction }
        );
    }
}
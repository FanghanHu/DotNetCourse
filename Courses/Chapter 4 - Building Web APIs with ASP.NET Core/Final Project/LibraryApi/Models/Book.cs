// ============================================================================
// Chapter 4 Final Project — Models/Book.cs
// ============================================================================
// The Book entity and its Genre enum. EF Core maps this class to a
// "Books" table automatically (convention over configuration).
//
// Prisma comparison:
//   model Book {
//     id          Int     @id @default(autoincrement())
//     title       String
//     author      String
//     isbn        String  @unique
//     publishedYear Int
//     genre       Genre
//   }
//   enum Genre { Fiction NonFiction Science History Biography }
// ============================================================================

namespace LibraryApi.Models;

// ----------------------------------------------------------------------------
// An enum maps to an int column by default — like a Prisma enum.
// ----------------------------------------------------------------------------
public enum Genre
{
    Fiction,
    NonFiction,
    Science,
    History,
    Biography
}

public class Book
{
    // Primary key by convention: "Id" or "BookId".
    public int Id { get; set; }

    public string Title { get; set; } = "";
    public string Author { get; set; } = "";

    // A unique constraint via data annotations — like @unique in Prisma.
    // (Fluent API via OnModelCreating is the alternative.)
    public string ISBN { get; set; } = "";

    public int PublishedYear { get; set; }
    public Genre Genre { get; set; }
}
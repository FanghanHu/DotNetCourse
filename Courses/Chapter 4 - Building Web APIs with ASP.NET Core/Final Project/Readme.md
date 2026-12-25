# Chapter 4 Final Project - REST API with EF Core

## Project overview

Build a complete **REST API** using ASP.NET Core that demonstrates all Chapter 4 concepts:

- Minimal APIs or Controllers
- Entity Framework Core for data access
- Dependency injection
- Middleware

## What the application does

Build a REST API for managing a **Book Library**. The API should support:

1. **List** all books
2. **Get** a book by ID
3. **Add** a new book
4. **Update** a book
5. **Delete** a book
6. **Search** books by title or author

## Requirements

### Data model

- A `Book` entity with:
  - `Id` (int, primary key)
  - `Title` (string)
  - `Author` (string)
  - `ISBN` (string)
  - `PublishedYear` (int)
  - `Genre` (enum: Fiction, NonFiction, Science, History, Biography)

- A `LibraryContext` (DbContext) with a `DbSet<Book>`

### API endpoints

Choose either **Minimal APIs** or **Controllers** (or both):

#### GET /api/books
- Returns all books
- Supports query parameters: `?genre=Fiction`, `?author=...`

#### GET /api/books/{id}
- Returns a single book by ID
- Returns 404 if not found

#### POST /api/books
- Accepts a JSON body with book data
- Returns the created book with its ID
- Returns 400 if validation fails

#### PUT /api/books/{id}
- Updates an existing book
- Returns the updated book
- Returns 404 if not found

#### DELETE /api/books/{id}
- Deletes a book
- Returns 204 on success
- Returns 404 if not found

#### GET /api/books/search
- Query parameter: `?q=...` (searches title and author)
- Returns matching books

### Additional requirements

1. **Use Entity Framework Core** with SQLite (or InMemory for simplicity)
2. **Use migrations** to create the database
3. **Use dependency injection** for the DbContext
4. **Add custom middleware** for logging requests (optional but encouraged)
5. **Seed data** on startup (add 5-10 sample books)

## Starter code

This folder contains a complete reference solution:

- `LibraryApi/` — an ASP.NET Core Web API project (`dotnet new webapi`)
- `LibraryApi/Models/Book.cs` — the `Book` entity and `Genre` enum
- `LibraryApi/Models/LibraryContext.cs` — the `DbContext` with a unique ISBN index and 7 seeded books
- `LibraryApi/Controllers/BooksController.cs` — full CRUD + search with async EF Core queries
- `LibraryApi/Middleware/RequestLoggingMiddleware.cs` — request logging middleware
- `LibraryApi/Program.cs` — DI registration (scoped `LibraryContext`), seed-on-startup, and the middleware pipeline

> **Tip:** Try building it yourself from the Requirements section above before
> comparing with the reference solution. Every file is heavily commented.

## How to run

```bash
cd LibraryApi
dotnet run
```

The API creates `library.db` (SQLite, next to the executable) with seed
data on first run — no migrations or external database needed. Use the
port printed in the console (or pass `--urls http://localhost:5199`).

> **Note on migrations:** this solution uses `EnsureCreated()` for
> simplicity (like `prisma db push`). For real projects, use migrations:
> `dotnet tool install --global dotnet-ef`, then
> `dotnet ef migrations add InitialCreate` and `dotnet ef database update`.

## Testing the API

Use curl or a REST client to test (adjust the port to what the console prints):

```bash
# List all books
curl http://localhost:5199/api/books

# Filter by genre
curl "http://localhost:5199/api/books?genre=Fiction"

# Get a specific book
curl http://localhost:5199/api/books/3

# Add a book
curl -X POST http://localhost:5199/api/books \
  -H "Content-Type: application/json" \
  -d '{"title":"The Hobbit","author":"J.R.R. Tolkien","isbn":"978-0547928227","publishedYear":1937,"genre":0}'

# Search (case-sensitive on SQLite's default collation — try "Dune")
curl "http://localhost:5199/api/books/search?q=Dune"
```

## Learning objectives

By completing this project, you will have practiced:

- Building a REST API with ASP.NET Core
- Using Entity Framework Core for data access
- Implementing CRUD operations
- Using dependency injection
- Writing LINQ queries against a database
- Structuring a production-ready API

## Congratulations!

You have completed all four chapters of the .NET course collection. You now have a solid foundation in C# and ASP.NET Core and are ready to build real-world applications.

## Next steps

- Explore more advanced topics: authentication, authorization, SignalR, Blazor
- Read the [official ASP.NET Core documentation](https://learn.microsoft.com/en-us/aspnet/core/)
- Build your own projects to reinforce what you've learned
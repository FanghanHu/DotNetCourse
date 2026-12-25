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

This folder should contain:

- An ASP.NET Core Web API project (`dotnet new webapi`)
- A `Models/` folder with `Book.cs` and `LibraryContext.cs`
- A `Controllers/` folder (if using controllers) or `Program.cs` with Minimal API endpoints
- Migrations (generated with `dotnet ef migrations add InitialCreate`)

## How to run

```bash
# Install EF Core tools (if not already installed)
dotnet tool install --global dotnet-ef

# Create the database
dotnet ef database update

# Run the API
dotnet run
```

The API will start on `https://localhost:5001` (or similar). Use a tool like curl, Postman, or a browser to test the endpoints.

## Testing the API

Use curl or a REST client to test:

```bash
# List all books
curl https://localhost:5001/api/books

# Get a specific book
curl https://localhost:5001/api/books/1

# Add a book
curl -X POST https://localhost:5001/api/books \
  -H "Content-Type: application/json" \
  -d '{"title":"New Book","author":"Author Name","isbn":"123-456-789","publishedYear":2024,"genre":0}'

# Search
curl "https://localhost:5001/api/books/search?q=Harry"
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
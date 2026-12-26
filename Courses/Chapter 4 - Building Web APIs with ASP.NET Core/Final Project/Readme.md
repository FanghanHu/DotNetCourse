# Chapter 4 Final Project - REST API with EF Core (Test Suite)

## Project overview

This is the **final test** for Chapter 4 — and the last project in the course. The **LibraryApi** folder contains a COMPLETE, WORKING reference implementation of a REST API using ASP.NET Core. Your job is to **read the implementation** and make the integration tests pass.

Unlike the earlier chapters (where you fill in stub methods), this final project is about **reading and understanding real code**. The tests exercise the API end-to-end over real HTTP requests — this is how production ASP.NET Core projects are tested.

## What the API does

A REST API for managing a **Book Library** with full CRUD + search:

1. **List** all books (with `?genre=` and `?author=` filters)
2. **Get** a book by ID (404 when missing)
3. **Add** a new book (validation + duplicate ISBN checks)
4. **Update** a book
5. **Delete** a book
6. **Search** books by title or author (`?q=...`)

## How it works

The test project and the API live in the same project (a Web SDK project can also be a test project):

1. **Read the tests** in `LibraryApi/BooksApiTests.cs` — each test sends real HTTP requests to the API and checks the responses
2. **Run the tests** with `dotnet test` — they should all pass out of the box, because the reference implementation is complete
3. **Study the implementation** to understand how everything fits together:
   - `Program.cs` — DI registration and the middleware pipeline
   - `Controllers/BooksController.cs` — the CRUD + search endpoints
   - `Models/` — the `Book` entity and `LibraryContext` (EF Core DbContext with seed data)
   - `Middleware/RequestLoggingMiddleware.cs` — custom request-logging middleware

### Why the tests pass immediately

Because this project's goal is **reading comprehension**, not implementation. If you want a real challenge, try these exercises after the tests pass:

- Add a `PUT /api/books/{id}` validation test for an empty title
- Add an endpoint that returns the book count by genre
- Add pagination (`?page=1&pageSize=10`) to `GET /api/books`
- Write a test that proves the request-logging middleware logs requests

## Requirements (what the reference implementation demonstrates)

### Data model

- A `Book` entity with `Id`, `Title`, `Author`, `ISBN`, `PublishedYear`, and a `Genre` enum
- A `LibraryContext` (DbContext) with a `DbSet<Book>`, a unique ISBN index, and 7 seeded books

### API endpoints

| Endpoint | Behavior |
|---|---|
| `GET /api/books` | All books; supports `?genre=` and `?author=` |
| `GET /api/books/{id}` | Single book; 404 if not found |
| `POST /api/books` | Creates a book; 400 on validation failure or duplicate ISBN; 201 + Location header |
| `PUT /api/books/{id}` | Updates a book; 404 if not found |
| `DELETE /api/books/{id}` | Deletes a book; 204 on success; 404 if not found |
| `GET /api/books/search?q=` | Searches title and author; 400 without `?q=` |

### Additional concepts demonstrated

1. **Entity Framework Core** with SQLite (file-based, fully offline)
2. **Dependency injection** — the DbContext is registered as *scoped* (one per request)
3. **Custom middleware** for request logging
4. **Seed data** applied on startup via `EnsureCreated()` + `HasData`
5. **Integration testing** with `WebApplicationFactory` — the real app runs in memory during tests

## Files

- `LibraryApiFinalProject.slnx` — solution file that anchors the test harness's content-root search
- `LibraryApi/` — the complete reference implementation + `BooksApiTests.cs`

## How to run the tests

```bash
cd LibraryApi
dotnet test
```

All seven tests should pass against the reference implementation.

## How to run the API manually

```bash
cd LibraryApi
dotnet run
```

Then use the endpoints above with curl or a REST client (the console prints the port).

> **Note on migrations:** this solution uses `EnsureCreated()` for
> simplicity (like `prisma db push`). For real projects, use migrations:
> `dotnet tool install --global dotnet-ef`, then
> `dotnet ef migrations add InitialCreate` and `dotnet ef database update`.

## Learning objectives

By completing this project, you will have:

- Read a production-shaped ASP.NET Core API end to end
- Seen how DI, EF Core, controllers, and middleware fit together
- Learned how integration tests exercise a real web app in memory
- Reviewed correct HTTP semantics (201/204/400/404) in a real controller

## Congratulations!

You have reached the end of the .NET course collection. You now have a solid foundation in C# and ASP.NET Core and are ready to build real-world applications.

## Next steps

- Explore more advanced topics: authentication, authorization, SignalR, Blazor
- Read the [official ASP.NET Core documentation](https://learn.microsoft.com/en-us/aspnet/core/)
- Build your own projects to reinforce what you've learned
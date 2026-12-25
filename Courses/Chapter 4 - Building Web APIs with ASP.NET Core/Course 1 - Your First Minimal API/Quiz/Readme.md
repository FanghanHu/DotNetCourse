# Course 1 - Your First Minimal API: Quiz

## How the quiz works

This folder contains an xUnit test project. Each test verifies your understanding of Minimal APIs.

## Your task

1. Open `MinimalApiEndpoints.cs` — five endpoint handlers to implement (marked with TODOs)
2. Read `MinimalApiTests.cs` to understand the exact expected behavior
3. Run `dotnet test` from this directory to verify your answers

## What the tests check

The tests execute each handler's `IResult` against a fake HTTP context and
verify the **status codes** (200/201/204/400/404) and response bodies —
the same way a real server would:

| Test | What you must implement |
| --- | --- |
| `GetBooks_ReturnsAllBooks` | `Results.Ok(list)` → 200 |
| `GetBook_FoundAndNotFound` | Ok vs `Results.NotFound` → 200/404 |
| `CreateBook_AddsAndReturnsCreated` | `Results.Created` → 201 + store mutation |
| `CreateBook_RejectsEmptyTitle` | `Results.BadRequest` → 400 |
| `DeleteBook_RemovesAndReturnsNoContent` | `Results.NoContent` → 204, NotFound → 404 |
| `SearchBooks_FiltersByAuthor` | Query filtering + BadRequest for empty input |

## Topics covered

- Defining GET and POST endpoints
- Reading route parameters and query strings
- Returning JSON responses

## How to run

```bash
dotnet test
```

The quiz project uses the `Microsoft.NET.Sdk.Web` SDK so it can reference
`IResult` and the `Results` helpers without starting a server — the tests
execute handlers directly against a fake HTTP context.

## Next steps

Once all tests pass, proceed to [Course 2](../Course%202%20-%20Controllers%20and%20Routing/Readme.md).
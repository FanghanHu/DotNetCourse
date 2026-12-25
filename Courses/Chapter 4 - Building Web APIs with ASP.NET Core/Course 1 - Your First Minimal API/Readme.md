# Course 1 - Your First Minimal API

## What this course teaches

Minimal APIs are ASP.NET Core's lightweight way to build HTTP APIs. They're similar to Express.js but with built-in dependency injection and better performance.

By the end of this course, you will:

- Create a Minimal API project with `dotnet new web`
- Define HTTP endpoints (GET, POST, PUT, DELETE)
- Read request data (route parameters, query strings, JSON body)
- Return JSON responses

## Key concepts

| Concept | Express.js equivalent | Notes |
| --- | --- | --- |
| `app.MapGet()` | `app.get()` | Defines a GET endpoint |
| `app.MapPost()` | `app.post()` | Defines a POST endpoint |
| `Results.Ok()` | `res.json()` | Returns a JSON response |
| `Results.NotFound()` | `res.status(404)` | Returns 404 |

## Example project

The `Example/` folder contains a Minimal API that demonstrates:

1. A GET endpoint that returns a list
2. A GET endpoint with a route parameter (`/items/{id}`)
3. A POST endpoint that accepts JSON
4. Basic error handling (404 for not found)

Run it with:

```bash
dotnet run
```

## Quiz

The `Quiz/` folder contains an xUnit test project. You will fill in code to:

- Define Minimal API endpoints
- Return appropriate responses

Run the quiz with:

```bash
dotnet test
```

## Prerequisites

- Completion of [Chapter 3](../Readme.md)
- Familiarity with REST APIs and HTTP methods

## Next steps

After completing this course, move on to [Course 2 - Controllers and Routing](../Course%202%20-%20Controllers%20and%20Routing/Readme.md).
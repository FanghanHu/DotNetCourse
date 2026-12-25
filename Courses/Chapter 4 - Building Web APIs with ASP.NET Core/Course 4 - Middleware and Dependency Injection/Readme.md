# Course 4 - Middleware and Dependency Injection

## What this course teaches

Middleware and dependency injection (DI) are core ASP.NET Core concepts. Middleware is similar to Express.js middleware, and DI is built into the framework.

By the end of this course, you will:

- Understand the ASP.NET Core request pipeline
- Register services with dependency injection
- Write custom middleware
- Use constructor injection in controllers and services

## Key concepts

| Concept | Express.js equivalent | Notes |
| --- | --- | --- |
| Middleware | `app.use()` | Functions in the request pipeline |
| Dependency injection | — | Built-in; services are registered and injected |
| `IServiceCollection` | — | Container for registered services |
| Constructor injection | — | Dependencies passed via constructor |

## Example project

The `Example/` folder contains an API that demonstrates:

1. Registering a service with DI
2. Using constructor injection in a controller
3. Writing a simple custom middleware (e.g., logging)

Run it with:

```bash
dotnet run
```

## Quiz

The `Quiz/` folder contains an xUnit test project. You will fill in code to:

- Register services
- Write middleware

Run the quiz with:

```bash
dotnet test
```

## Prerequisites

- Completion of [Course 3](../Course%203%20-%20Entity%20Framework%20Core%20Basics/Readme.md)

## Final Project

After completing this course, build the [Chapter Final Project](../Final%20Project/Readme.md) — a complete REST API with EF Core, controllers, and middleware.
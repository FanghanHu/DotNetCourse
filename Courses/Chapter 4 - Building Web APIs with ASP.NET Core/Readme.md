# Chapter 4 - Building Web APIs with ASP.NET Core

This chapter transitions from console applications to building production-ready web APIs. It follows the official [ASP.NET Core tutorials](https://learn.microsoft.com/en-us/aspnet/core/tutorials/) including [Minimal APIs](https://learn.microsoft.com/en-us/aspnet/core/tutorials/min-web-api), [controller-based APIs](https://learn.microsoft.com/en-us/aspnet/core/tutorials/first-web-api), and [Entity Framework Core](https://learn.microsoft.com/en-us/ef/core/get-started/overview/first-app).

## What you will learn

- How ASP.NET Core compares to Express.js and other Node.js web frameworks
- Building REST APIs with both Minimal APIs and controller-based patterns
- Dependency injection and middleware (the ASP.NET Core equivalents of Express middleware)
- Entity Framework Core for database access (an ORM similar to Prisma or TypeORM)

## Courses

| # | Course | You will learn to |
| --- | --- | --- |
| 1 | [Your First Minimal API](./Course%201%20-%20Your%20First%20Minimal%20API/Readme.md) | Create simple HTTP endpoints without controllers |
| 2 | [Controllers and Routing](./Course%202%20-%20Controllers%20and%20Routing/Readme.md) | Build structured APIs with controllers and attribute routing |
| 3 | [Entity Framework Core Basics](./Course%203%20-%20Entity%20Framework%20Core%20Basics/Readme.md) | Define models, use migrations, and query databases |
| 4 | [Middleware and Dependency Injection](./Course%204%20-%20Middleware%20and%20Dependency%20Injection/Readme.md) | Configure services and write custom middleware |

## Final Project

The chapter ends with a [Final Project](./Final%20Project/Readme.md) — a complete REST API with Entity Framework Core, controllers, and middleware.

## Prerequisites

- Completion of [Chapter 3](../Chapter%203%20-%20Advanced%20C%23%20Concepts/Readme.md)
- Familiarity with REST APIs, HTTP methods, and JSON (assumes you've built Express/Koa/Fastify apps)
- Basic SQL knowledge helpful but not required

## How to work through this chapter

1. Read each course's `Readme.md`, then study the commented `Example/` project and run it with `dotnet run`.
2. Complete the `Quiz/` by filling in the stubbed code, then run `dotnet test` until all tests pass.
3. When all four courses are complete, build the Final Project from scratch.
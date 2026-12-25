# Course 2 - Controllers and Routing

## What this course teaches

Controllers provide a structured way to organize API endpoints. This is similar to using routers in Express.js, but with attribute-based routing and built-in model binding.

By the end of this course, you will:

- Create controller-based APIs with `dotnet new webapi`
- Use `[ApiController]`, `[HttpGet]`, `[HttpPost]`, etc.
- Understand attribute routing (`[Route("api/[controller]")]`)
- Use model binding to read request data

## Key concepts

| Concept | Express.js equivalent | Notes |
| --- | --- | --- |
| `[ApiController]` | — | Marks a class as an API controller |
| `[HttpGet]`, `[HttpPost]` | `router.get()`, `router.post()` | Attribute routing |
| Model binding | `req.body`, `req.params`, `req.query` | Automatic binding from request |
| `[Route]` | `router.use('/path')` | Defines the route prefix |

## Example project

The `Example/` folder contains a controller-based API that demonstrates:

1. A `TodoItemsController` with CRUD operations
2. Attribute routing and model binding
3. Returning appropriate HTTP status codes

Run it with:

```bash
dotnet run
```

## Quiz

The `Quiz/` folder contains an xUnit test project. You will fill in code to:

- Create controllers with attribute routing
- Use model binding

Run the quiz with:

```bash
dotnet test
```

## Prerequisites

- Completion of [Course 1](../Course%201%20-%20Your%20First%20Minimal%20API/Readme.md)

## Next steps

After completing this course, move on to [Course 3 - Entity Framework Core Basics](../Course%203%20-%20Entity%20Framework%20Core%20Basics/Readme.md).
# Course 4 - Exception Handling

## What this course teaches

Exceptions are how C# handles errors. This is similar to JavaScript's `try`/`catch`, but C# has a richer exception hierarchy and encourages you to handle exceptions explicitly.

By the end of this course, you will:

- Use `try`/`catch`/`finally` blocks
- Throw exceptions with `throw`
- Create custom exception types
- Understand exception filters and best practices

## Key concepts

| Concept | JavaScript equivalent | Notes |
| --- | --- | --- |
| `try`/`catch` | `try`/`catch` | Same concept, but C# is more structured |
| `finally` | `finally` | Always runs, even if an exception is thrown |
| `throw` | `throw` | Throws an exception |
| Custom exceptions | `class MyError extends Error` | C# exceptions derive from `Exception` |

## Example project

The `Example/` folder contains a console application that demonstrates:

1. Catching and handling exceptions
2. Using `finally` for cleanup
3. Creating a custom exception type
4. Exception filters with `when`

Run it with:

```bash
dotnet run
```

## Quiz

The `Quiz/` folder contains an xUnit test project. You will fill in code to:

- Handle exceptions
- Create custom exceptions

Run the quiz with:

```bash
dotnet test
```

## Prerequisites

- Completion of [Course 3](../Course%203%20-%20Async%20and%20Await/Readme.md)

## Final Project

After completing this course, build the [Chapter Final Project](../Final%20Project/Readme.md) — a Data Processor that uses generics, LINQ, and async patterns.
# Course 3 - Async and Await

## What this course teaches

Asynchronous programming lets you write non-blocking code. JavaScript developers know this from Promises and `async`/`await`. C#'s `async`/`await` is similar but uses `Task` instead of `Promise`.

By the end of this course, you will:

- Use `async` and `await` keywords
- Understand `Task` and `Task<T>` (C#'s equivalent of `Promise`)
- Know when to use `async`/`await` vs synchronous code
- Avoid common pitfalls (blocking, deadlocks)

## Key concepts

| Concept | JavaScript equivalent | Notes |
| --- | --- | --- |
| `Task` | `Promise<void>` | Represents an asynchronous operation |
| `Task<T>` | `Promise<T>` | Represents an operation that returns a value |
| `async` | `async` | Marks a method as asynchronous |
| `await` | `await` | Waits for a task to complete |

## Example project

The `Example/` folder contains a console application that demonstrates:

1. An `async` method that returns `Task<string>`
2. Using `await` to call asynchronous methods
3. Simulating I/O work with `Task.Delay`

Run it with:

```bash
dotnet run
```

## Quiz

The `Quiz/` folder contains an xUnit test project. You will fill in code to:

- Write async methods
- Use `await` correctly

Run the quiz with:

```bash
dotnet test
```

## Prerequisites

- Completion of [Course 2](../Course%202%20-%20LINQ%20-%20Language%20Integrated%20Query/Readme.md)

## Next steps

After completing this course, move on to [Course 4 - Exception Handling](../Course%204%20-%20Exception%20Handling/Readme.md).
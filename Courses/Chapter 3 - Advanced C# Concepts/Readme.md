# Chapter 3 - Advanced C# Concepts

This chapter covers the features that make C# powerful for production applications: generics, LINQ, async/await, and robust error handling. These concepts follow the official [advanced C# documentation](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/) and [asynchronous programming guide](https://learn.microsoft.com/en-us/dotnet/csharp/asynchronous-programming/).

## What you will learn

- Generic types and methods (similar to TypeScript generics, but with runtime type erasure differences)
- LINQ (Language Integrated Query) for working with collections declaratively
- `async`/`await` for non-blocking I/O and parallel work (compares to JavaScript Promises)
- Exception handling patterns and best practices

## Courses

| # | Course | You will learn to |
| --- | --- | --- |
| 1 | [Generics and Type Parameters](./Course%201%20-%20Generics%20and%20Type%20Parameters/Readme.md) | Create reusable generic types and methods |
| 2 | [LINQ - Language Integrated Query](./Course%202%20-%20LINQ%20-%20Language%20Integrated%20Query/Readme.md) | Query and transform collections with fluent syntax |
| 3 | [Async and Await](./Course%203%20-%20Async%20and%20Await/Readme.md) | Write non-blocking code with `Task` and `async`/`await` |
| 4 | [Exception Handling](./Course%204%20-%20Exception%20Handling/Readme.md) | Use `try`/`catch`/`finally`, custom exceptions, and validation |

## Final Project

The chapter ends with a [Final Project](./Final%20Project/Readme.md) — a console "Data Processor" that uses generics, LINQ, and async patterns.

## Prerequisites

- Completion of [Chapter 2](../Chapter%202%20-%20Object-Oriented%20Programming%20in%20C%23/Readme.md)
- Familiarity with JavaScript Promises and array methods (`map`, `filter`, `reduce`)

## How to work through this chapter

1. Read each course's `Readme.md`, then study the commented `Example/` project and run it with `dotnet run`.
2. Complete the `Quiz/` by filling in the stubbed code, then run `dotnet test` until all tests pass.
3. When all four courses are complete, build the Final Project from scratch.
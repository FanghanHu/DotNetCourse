# .NET Course Collection

A collection of C# and .NET courses for developers who know JavaScript and modern web frameworks but are new to C# and .NET.

## Who this is for

- You have shipped JavaScript/TypeScript applications (Node.js, Express, React, etc.)
- You have never (or almost never) written C# or used .NET
- Every concept is introduced with a note about the closest JavaScript equivalent

## Structure

Courses live under [Courses/](./Courses) and are grouped into chapters. Each chapter ends with a **Final Project** that combines everything taught in the chapter's courses.

| Chapter | Topic |
| --- | --- |
| [Chapter 1 - Getting Started with C# and .NET](./Courses/Chapter%201%20-%20Getting%20Started%20with%20C%23%20and%20.NET) | Language setup, basics, control flow, collections |
| [Chapter 2 - Object-Oriented Programming in C#](./Courses/Chapter%202%20-%20Object-Oriented%20Programming%20in%20C%23) | Classes, inheritance, interfaces, records |
| [Chapter 3 - Advanced C# Concepts](./Courses/Chapter%203%20-%20Advanced%20C%23%20Concepts) | Generics, LINQ, async/await, exceptions |
| [Chapter 4 - Building Web APIs with ASP.NET Core](./Courses/Chapter%204%20-%20Building%20Web%20APIs%20with%20ASP.NET%20Core) | Minimal APIs, controllers, EF Core, middleware |

Each course contains:

- **Example/** — a runnable console (or web) project with extensive `//` comments explaining each concept as it appears
- **Quiz/** — an xUnit test project where you fill in code; run `dotnet test` to check your answers

## Environment

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Visual Studio Code](https://code.visualstudio.com/) with the [C# Dev Kit](https://marketplace.visualstudio.com/items?itemName=ms-dotnettools.csdevkit) extension

## Quick start

```bash
# Run an example
dotnet run

# Run a course's quiz (all tests must pass to complete the course)
dotnet test

# Run a single quiz test
dotnet test --filter "FullyQualifiedName~<TestName>"
```

## For AI agents and contributors

See [AGENTS.md](./AGENTS.md) for course structure conventions, code style, teaching conventions, and the course creation workflow. Progress is tracked in [Tools/course_creation_log.log](./Tools/course_creation_log.log).
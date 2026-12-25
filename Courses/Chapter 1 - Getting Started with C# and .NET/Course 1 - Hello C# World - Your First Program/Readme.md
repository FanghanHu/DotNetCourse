# Course 1 - Hello C# World - Your First Program

## What this course teaches

This is the first course in the collection. It walks a JavaScript developer through the absolute basics of setting up a .NET development environment and running a C# program, using the familiar "Hello, World" as the entry point.

By the end of this course, you will:

- Understand how .NET projects are structured (`.csproj`, `Program.cs`, namespaces)
- Know how to create a console project with `dotnet new console`
- Run a program with `dotnet run` and understand what happens under the hood
- Compare the .NET workflow to `npm init` / `node` / `npx`
- Understand top-level statements (C# 9+) vs the traditional `Main` method pattern

## Key concepts

| Concept | JavaScript equivalent | Notes |
| --- | --- | --- |
| `dotnet new console` | `npm init` or `npx create-app` | Scaffolds a project with a `.csproj` file |
| `Program.cs` | `index.js` | The entry point of a C# console application |
| `Console.WriteLine` | `console.log` | Writes to standard output |
| `namespace` | ES6 module scope | Organizes types; optional in small programs |
| Top-level statements | — | No `Main` method required; C# 9+ feature |

## Example project

The `Example/` folder contains a fully commented console application that:

1. Prints "Hello, World!"
2. Prints the current user name
3. Demonstrates string interpolation (`$"Hello, {name}!"`)

Run it with:

```bash
dotnet run
```

## Quiz

The `Quiz/` folder contains an xUnit test project with stubbed code. Your task is to fill in the missing pieces to make the tests pass.

Run the quiz with:

```bash
dotnet test
```

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) installed
- [Visual Studio Code](https://code.visualstudio.com/) with the [C# Dev Kit](https://marketplace.visualstudio.com/items?itemName=ms-dotnettools.csdevkit) extension

## Next steps

After completing this course, move on to [Course 2 - Variables and Data Types](../Course%202%20-%20Variables%20and%20Data%20Types/Readme.md).
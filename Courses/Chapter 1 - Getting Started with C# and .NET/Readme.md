# Chapter 1 - Getting Started with C# and .NET

This chapter takes a JavaScript developer from zero to writing small C# console programs. It follows the official [Tour of C# beginner tutorials](https://learn.microsoft.com/en-us/dotnet/csharp/tour-of-csharp/tutorials/) and the [Get Started with .NET](https://learn.microsoft.com/en-us/training/dotnet/) path from Microsoft Learn, adapted for an audience that already programs in JavaScript.

## What you will learn

- How the .NET runtime, SDK, and C# language relate to the Node.js ecosystem
- How to create, build, and run programs with the `dotnet` CLI
- C# syntax basics: types, variables, conditionals, loops
- The core collection type (`List<T>`) and how it compares to JavaScript arrays

## Courses

| # | Course | You will learn to |
| --- | --- | --- |
| 1 | [Hello C# World - Your First Program](./Course%201%20-%20Hello%20C%23%20World%20-%20Your%20First%20Program/Readme.md) | Set up the SDK, run `dotnet run`, understand project structure |
| 2 | [Variables and Data Types](./Course%202%20-%20Variables%20and%20Data%20Types/Readme.md) | Declare variables, use value vs reference types, string interpolation |
| 3 | [Control Flow - Loops and Conditionals](./Course%203%20-%20Control%20Flow%20-%20Loops%20and%20Conditionals/Readme.md) | Use `if`/`switch`, `for`/`foreach`/`while`, and pattern matching basics |
| 4 | [Collections and Arrays](./Course%204%20-%20Collections%20and%20Arrays/Readme.md) | Work with arrays, `List<T>`, dictionaries, and simple iteration |

## Final Project

The chapter ends with a [Final Project](./Final%20Project/Readme.md) — a console "Task Tracker" that combines every concept from the chapter.

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) installed (verify with `dotnet --version`)
- [Visual Studio Code](https://code.visualstudio.com/) with the [C# Dev Kit](https://marketplace.visualstudio.com/items?itemName=ms-dotnettools.csdevkit) extension
- No prior C# or .NET experience required

## How to work through this chapter

1. Read each course's `Readme.md`, then study the commented `Example/` project and run it with `dotnet run`.
2. Complete the `Quiz/` by filling in the stubbed code, then run `dotnet test` until all tests pass.
3. When all four courses are complete, build the Final Project from scratch.
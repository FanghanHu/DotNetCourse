# Chapter 2 - Object-Oriented Programming in C#

JavaScript developers already use objects daily, but C# is a *statically typed* language where objects come from classes you define up front. This chapter covers the C# type system in depth, following the official [object-oriented C# tutorials](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/tutorials/oop) and [type system documentation](https://learn.microsoft.com/en-us/dotnet/fundamentals/types/).

## What you will learn

- How classes, objects, and properties differ from JavaScript object literals and prototype-based inheritance
- Value types (`struct`) vs reference types (`class`) and what that means at runtime
- Inheritance, polymorphism, and interfaces (closest to TypeScript interfaces, but enforced at compile time)
- Modern C#: `record` types, init-only setters, and pattern matching (features JavaScript/TypeScript developers will find familiar)

## Courses

| # | Course | You will learn to |
| --- | --- | --- |
| 1 | [Classes and Objects](./Course%201%20-%20Classes%20and%20Objects/Readme.md) | Define classes, properties, methods, constructors |
| 2 | [Inheritance and Polymorphism](./Course%202%20-%20Inheritance%20and%20Polymorphism/Readme.md) | Base/derived classes, `virtual`/`override`, method dispatch |
| 3 | [Interfaces and Abstract Classes](./Course%203%20-%20Interfaces%20and%20Abstract%20Classes/Readme.md) | Contracts, abstraction, and dependency inversion |
| 4 | [Records and Value Types](./Course%204%20-%20Records%20and%20Value%20Types/Readme.md) | `record` types, `struct`, immutability, value equality |

## Final Project

The chapter ends with a [Final Project](./Final%20Project/Readme.md) — a console "Inventory System" with class hierarchies, interfaces, and records.

## Prerequisites

- Completion of [Chapter 1](../Chapter%201%20-%20Getting%20Started%20with%20C%23%20and%20.NET/Readme.md) or equivalent C# basics knowledge
- Familiarity with JavaScript objects, prototypes, and ES6 classes

## How to work through this chapter

1. Read each course's `Readme.md`, then study the commented `Example/` project and run it with `dotnet run`.
2. Complete the `Quiz/` by filling in the stubbed code, then run `dotnet test` until all tests pass.
3. When all four courses are complete, build the Final Project from scratch.
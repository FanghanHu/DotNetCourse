# Course 1 - Generics and Type Parameters

## What this course teaches

Generics let you write reusable code that works with any type. TypeScript developers know generics from interfaces and functions. C# generics are similar but have different runtime behavior (no type erasure like Java).

By the end of this course, you will:

- Define generic methods and classes
- Use type parameters (`<T>`)
- Constrain generics with `where` clauses
- Understand how generics differ from TypeScript generics

## Key concepts

| Concept | TypeScript equivalent | Notes |
| --- | --- | --- |
| `List<T>` | `Array<T>` | Generic collection type |
| `<T>` | `<T>` | Type parameter syntax is the same |
| `where T : IComparable<T>` | `T extends Comparable<T>` | Type constraints |

## Example project

The `Example/` folder contains a console application that demonstrates:

1. A generic `Swap<T>` method
2. A generic `Stack<T>` class
3. Type constraints with `where` clauses

Run it with:

```bash
dotnet run
```

## Quiz

The `Quiz/` folder contains an xUnit test project. You will fill in code to:

- Define generic methods and classes
- Use type constraints

Run the quiz with:

```bash
dotnet test
```

## Prerequisites

- Completion of [Chapter 2](../Readme.md)

## Next steps

After completing this course, move on to [Course 2 - LINQ](../Course%202%20-%20LINQ%20-%20Language%20Integrated%20Query/Readme.md).
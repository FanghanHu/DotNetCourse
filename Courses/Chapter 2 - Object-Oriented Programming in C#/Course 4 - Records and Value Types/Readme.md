# Course 4 - Records and Value Types

## What this course teaches

C# has two kinds of types: reference types (`class`) and value types (`struct`). Records (C# 9+) are a special kind of reference type optimized for data. This course covers when to use each and how they differ.

By the end of this course, you will:

- Understand value types vs reference types
- Use `record` types for immutable data
- Know when to use `struct` vs `class`
- Understand value equality vs reference equality

## Key concepts

| Concept | JavaScript equivalent | Notes |
| --- | --- | --- |
| `record` | — | C# 9+ feature; immutable by default, value-based equality |
| `struct` | — | Value type; stored on stack, copied on assignment |
| Value equality | — | `record` compares by value, `class` compares by reference |

## Example project

The `Example/` folder contains a console application that demonstrates:

1. Defining a `record` type (`PersonRecord`)
2. Comparing a `record` vs a `class` (equality behavior)
3. Creating a simple `struct` type
4. Understanding when types are copied vs shared

Run it with:

```bash
dotnet run
```

## Quiz

The `Quiz/` folder contains an xUnit test project. You will fill in code to:

- Define records and structs
- Understand equality semantics

Run the quiz with:

```bash
dotnet test
```

## Prerequisites

- Completion of [Course 3](../Course%203%20-%20Interfaces%20and%20Abstract%20Classes/Readme.md)

## Final Project

After completing this course, build the [Chapter Final Project](../Final%20Project/Readme.md) — an Inventory System with classes, interfaces, and records.
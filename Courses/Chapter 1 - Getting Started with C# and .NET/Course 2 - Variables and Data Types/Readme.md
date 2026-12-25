# Course 2 - Variables and Data Types

## What this course teaches

JavaScript is dynamically typed — variables can hold any value and types are checked at runtime. C# is *statically typed* — every variable has a type known at compile time. This course covers the C# type system and how to declare and work with variables.

By the end of this course, you will:

- Declare variables with explicit types (`int`, `string`, `double`) or type inference (`var`)
- Understand value types vs reference types
- Use string interpolation and string formatting
- Know the difference between `null` and `undefined` (C# has `null` only)

## Key concepts

| Concept | JavaScript equivalent | Notes |
| --- | --- | --- |
| `int`, `double`, `bool` | `number`, `boolean` | C# has separate types for integers and floats |
| `string` | `string` | Immutable in both languages |
| `var` | `let` or `const` | Type inferred at compile time, not dynamic |
| Value types (`int`, `struct`) | — | Stored on the stack, copied on assignment |
| Reference types (`class`, `string`) | Objects | Stored on the heap, reference copied |
| `null` | `null` or `undefined` | C# has `null` only; nullable reference types optional |

## Example project

The `Example/` folder contains a console application that demonstrates:

1. Declaring variables with explicit types and `var`
2. Performing arithmetic and seeing integer division vs floating-point division
3. Using string interpolation
4. Demonstrating value types vs reference types (what happens when you assign and modify)

Run it with:

```bash
dotnet run
```

## Quiz

The `Quiz/` folder contains an xUnit test project. You will fill in code to:

- Declare variables of specific types
- Perform type-safe operations
- Understand when a value is copied vs when a reference is shared

Run the quiz with:

```bash
dotnet test
```

## Prerequisites

- Completion of [Course 1](../Course%201%20-%20Hello%20C%23%20World%20-%20Your%20First%20Program/Readme.md)

## Next steps

After completing this course, move on to [Course 3 - Control Flow](../Course%203%20-%20Control%20Flow%20-%20Loops%20and%20Conditionals/Readme.md).
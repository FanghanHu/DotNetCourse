# Course 3 - Control Flow - Loops and Conditionals

## What this course teaches

Control flow is how programs make decisions and repeat work. This course covers the C# versions of conditionals and loops, plus pattern matching — a powerful C# feature that goes beyond what JavaScript offers.

By the end of this course, you will:

- Use `if`/`else if`/`else` and the ternary operator (`? :`)
- Use `switch` statements and switch expressions (C# 8+)
- Loop with `for`, `foreach`, and `while`
- Use pattern matching to simplify complex conditions (C# 9+)

## Key concepts

| Concept | JavaScript equivalent | Notes |
| --- | --- | --- |
| `if`/`else` | `if`/`else` | Same syntax and behavior |
| Ternary `? :` | Ternary `? :` | Same syntax |
| `switch` | `switch` | C# `switch` is more powerful (expressions, patterns) |
| `for` | `for` | Same syntax |
| `foreach` | `for...of` | Iterates any `IEnumerable<T>` |
| `while` | `while` | Same behavior |
| Pattern matching | — | No direct JS equivalent; powerful feature |

## Example project

The `Example/` folder contains a console application that demonstrates:

1. Using `if`/`else` and `switch` to categorize values
2. All three loop types (`for`, `foreach`, `while`)
3. Pattern matching with `switch` expressions (C# 9+)
4. The `is` and `not` keywords in patterns

Run it with:

```bash
dotnet run
```

## Quiz

The `Quiz/` folder contains an xUnit test project. You will fill in code to:

- Implement control flow logic
- Use pattern matching to handle different cases

Run the quiz with:

```bash
dotnet test
```

## Prerequisites

- Completion of [Course 2](../Course%202%20-%20Variables%20and%20Data%20Types/Readme.md)

## Next steps

After completing this course, move on to [Course 4 - Collections and Arrays](../Course%204%20-%20Collections%20and%20Arrays/Readme.md).
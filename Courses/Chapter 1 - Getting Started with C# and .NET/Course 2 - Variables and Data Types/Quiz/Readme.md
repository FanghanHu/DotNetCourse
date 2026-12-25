# Course 2 - Variables and Data Types: Quiz

## How the quiz works

This folder contains an xUnit test project. Each test verifies your understanding of C#'s type system.

## Your task

1. Open `TypeBasics.cs` — you will find six stubbed methods marked with `TODO` comments
2. Read `TypeBasicsTests.cs` to understand exactly what each method must do
3. Replace each `throw new NotImplementedException();` with working code
4. Run `dotnet test` from this directory to verify your answers

## What the tests check

| Test | What you must implement |
| --- | --- |
| `DivideInts_TruncatesRemainder` | Integer division that truncates (7 / 2 → 3) |
| `DivideDoubles_KeepsFraction` | Floating-point division (7 / 2 → 3.5) |
| `IsEven_DetectsEvenNumbers` | Modulo operator to find even numbers |
| `CopyValue_DoesNotAffectOriginal` | Value types are copied on assignment |
| `BumpFirst_ModifiesArrayInPlace` | Reference types share data (arrays) |
| `Describe_UsesStringInterpolation` | Build `"Alice is 30 years old."` with `$"..."` |

## Topics covered

- Declaring variables with explicit types and `var`
- Integer vs floating-point arithmetic
- Value types vs reference types (what gets copied)
- String interpolation

## How to run

```bash
dotnet test
```

## Next steps

Once all tests pass, proceed to [Course 3](../Course%203%20-%20Control%20Flow%20-%20Loops%20and%20Conditionals/Readme.md).
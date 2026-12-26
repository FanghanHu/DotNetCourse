# Course 1 - Generics and Type Parameters: Quiz

## How the quiz works

This folder contains an xUnit test project. Each test verifies your understanding of generics.

## Your task

1. Open `Generics.cs` — you will find **six TODOs with BLANK signatures** (shown as `___`)
2. Read `GenericsTests.cs` to understand the exact expected behavior
3. Replace each `___` with the correct type parameter, constraint, or type name
4. Run `dotnet test` from this directory to verify your answers

**This quiz is different from the others**: you must write the method/class **signatures** yourself, not just the bodies. The type parameter names (`<T>`) and constraints (`where T : ...`) are what this course teaches — the compiler will enforce them.

## What the tests check

| Test | What you must declare and implement |
| --- | --- |
| `FirstOf_ReturnsFirstArgument` | An unconstrained generic method signature + body |
| `Largest_FindsBiggestItem` | `where T : IComparable<T>` constraint + `CompareTo` logic |
| `Pair_StoresAndFormatsTwoValues` | A generic class with properties, constructor, and `ToString` |
| `Factory_CreatesNewInstances` | `where T : new()` constraint + `new T()` logic |
| `Map_ConvertsEveryItem` | Two type parameters + `Func<TIn, TOut>` delegate signature |
| `Sum_AddsAllItems` | `where T : INumber<T>` constraint + `T.Zero` and `+=` logic |

## Topics covered

- Generic methods and classes
- Type parameters and constraints
- Delegate types (`Func<TIn, TOut>`)
- Compile-time constraint enforcement

## How to run

```bash
dotnet test
```

## Next steps

Once all tests pass, proceed to [Course 2](../Course%202%20-%20LINQ%20-%20Language%20Integrated%20Query/Readme.md).
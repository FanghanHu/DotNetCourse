# Course 1 - Generics and Type Parameters: Quiz

## How the quiz works

This folder contains an xUnit test project. Each test verifies your understanding of generics.

## Your task

1. Open `Generics.cs` — you will find six TODOs describing what to implement
2. Read `GenericsTests.cs` to understand the exact expected behavior
3. Run `dotnet test` from this directory to verify your answers

## What the tests check

| Test | What you must implement |
| --- | --- |
| `FirstOf_ReturnsFirstArgument` | An unconstrained generic method |
| `Largest_FindsBiggestItem` | `where T : IComparable<T>` constraint + `CompareTo` |
| `Pair_StoresAndFormatsTwoValues` | A generic class with properties and `ToString` |
| `Factory_CreatesNewInstances` | `where T : new()` constraint + `new T()` |
| `Map_ConvertsEveryItem` | Two type parameters + `Func<TIn, TOut>` delegate |
| `Sum_AddsAllItems` | `where T : INumber<T>` constraint + `T.Zero` |

## Topics covered

- Generic methods and classes
- Type parameters and constraints

## How to run

```bash
dotnet test
```

## Next steps

Once all tests pass, proceed to [Course 2](../Course%202%20-%20LINQ%20-%20Language%20Integrated%20Query/Readme.md).
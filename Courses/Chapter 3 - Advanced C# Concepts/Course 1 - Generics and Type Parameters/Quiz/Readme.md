# Course 1 - Generics and Type Parameters: Quiz

## How the quiz works

This folder contains an xUnit test project. Each test verifies your understanding of generics.

## Your task

1. Open `Generics.cs` — it contains **seven TODOs and no code**: each comment describes exactly one member you must create, including its full signature, constraints, parameters, and return type
2. Read `GenericsTests.cs` to see how each member is called
3. **Write every declaration yourself** — type parameters (`<T>`), constraints (`where T : ...`), properties, constructors, and method bodies
4. Run `dotnet test` from this directory to verify your answers

The test project won't compile at first — the members don't exist yet. That's expected: read the compile errors, create the members one at a time, and re-run the tests after each addition. Constraints are what make operations like `CompareTo`, `new T()`, or `+=` legal on an unknown type `T`, so the compiler errors are your guide.

## What the tests check

| Test | What you must create |
| --- | --- |
| `FirstOf_ReturnsFirstArgument` | An unconstrained generic method |
| `Largest_FindsBiggestItem` | A method with `where T : IComparable<T>` + comparison logic |
| `Pair_StoresAndFormatsTwoValues` | A generic class: properties, constructor, `ToString` |
| `Factory_CreatesNewInstances` | A generic class with `where T : new()` + `new T()` |
| `Map_ConvertsEveryItem` | A method with two type parameters + `Func<TIn, TOut>` delegate |
| `Sum_AddsAllItems` | A method with `where T : INumber<T>` + `T.Zero` accumulation |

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
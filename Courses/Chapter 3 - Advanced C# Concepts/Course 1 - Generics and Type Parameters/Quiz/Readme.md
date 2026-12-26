# Course 1 - Generics and Type Parameters: Quiz

## How the quiz works

This folder contains an xUnit test project. Each test verifies your understanding of generics.

## Your task

1. Open `Generics.cs` — you will find six TODOs describing what to build
2. Read `GenericsTests.cs` to see exactly how each member is called
3. **Write the generic signatures yourself**: the TODOs describe the behavior, but you must figure out the type parameters (`<T>`), the constraints (`where T : ...`), and the parameter/return types
4. Then fill in the method bodies
5. Run `dotnet test` from this directory to verify your answers

The signatures are the lesson: constraints are what make operations like `CompareTo`, `new T()`, or `+` legal on an unknown type `T`. If your code doesn't compile, the compiler error is telling you which constraint you're missing.

## What the tests check

| Test | What you must write |
| --- | --- |
| `FirstOf_ReturnsFirstArgument` | An unconstrained generic method signature + body |
| `Largest_FindsBiggestItem` | A signature with `where T : IComparable<T>` + comparison logic |
| `Pair_StoresAndFormatsTwoValues` | A generic class: properties, constructor, `ToString` |
| `Factory_CreatesNewInstances` | A generic class with `where T : new()` + `new T()` |
| `Map_ConvertsEveryItem` | Two type parameters + `Func<TIn, TOut>` delegate |
| `Sum_AddsAllItems` | A numeric constraint (`INumber<T>`) + `T.Zero` accumulation |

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
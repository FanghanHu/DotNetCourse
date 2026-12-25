# Course 4 - Collections and Arrays: Quiz

## How the quiz works

This folder contains an xUnit test project. Each test verifies your understanding of collections.

## Your task

1. Open `Collections.cs` — you will find six stubbed methods marked with `TODO` comments
2. Read `CollectionsTests.cs` to understand exactly what each method must do
3. Replace each `throw new NotImplementedException();` with working code
4. Run `dotnet test` from this directory to verify your answers

## What the tests check

| Test | What you must implement |
| --- | --- |
| `BuildFruitList_ReturnsExpectedList` | Creating a `List<T>` with initial values |
| `AddEvenNumbers_ReturnsEvensUpToMax` | Loop + `Add()` |
| `RemoveItem_RemovesFirstOccurrence` | `List.Remove` |
| `BuildAges_ReturnsExpectedDictionary` | Creating a `Dictionary<K,V>` |
| `GetAgeOrZero_ReturnsZeroForMissingKey` | Safe lookup with `TryGetValue` |
| `CountGreaterThan_CountsMatches` | Iterating a list with a counter |

## Topics covered

- Creating and indexing arrays
- Using `List<T>` methods (`Add`, `Remove`, `Contains`)
- `Dictionary<TKey, TValue>` operations

## How to run

```bash
dotnet test
```

## Next steps

Once all tests pass, build the [Chapter Final Project](../Final%20Project/Readme.md).
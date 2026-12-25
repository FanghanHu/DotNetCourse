# Course 2 - LINQ - Language Integrated Query: Quiz

## How the quiz works

This folder contains an xUnit test project. Each test verifies your understanding of LINQ.

## Your task

1. Open `LinqQueries.cs` — six query methods to implement with LINQ method syntax
2. Read `LinqQueriesTests.cs` to understand the exact expected behavior
3. Run `dotnet test` from this directory to verify your answers

## What the tests check

| Test | What you must implement |
| --- | --- |
| `CheapProducts_FiltersByPrice` | `Where` + `Select` + `ToList` |
| `ByStock_SortsAscending` | `OrderBy` with a key selector |
| `TotalValue_SumsInventoryValue` | `Sum` with a selector |
| `FindByName_ReturnsNullWhenMissing` | `FirstOrDefault` (safe lookup) |
| `TopExpensiveInCategory_ChainsOperations` | Chaining + `OrderByDescending` + `Take` |
| `HasLowStock_ChecksExistence` | `Any` |

## Topics covered

- `Where`, `Select`, `OrderBy`
- Chaining LINQ operations
- Lazy evaluation

## How to run

```bash
dotnet test
```

## Next steps

Once all tests pass, proceed to [Course 3](../Course%203%20-%20Async%20and%20Await/Readme.md).
# Course 3 - Entity Framework Core Basics: Quiz

## How the quiz works

This folder contains an xUnit test project. Each test verifies your understanding of EF Core.

## Your task

1. Open `ShopContext.cs` — complete the `ShopContext` (DbSet + constructor) and implement five query methods in `ShopQueries`
2. Read `EfCoreTests.cs` to understand the exact expected behavior
3. Run `dotnet test` from this directory to verify your answers

> **Note:** the project won't compile until you fix TODO #1 (the context
> constructor) — the compiler error is intentional and is your first hint.

## What the tests check

The tests run against a real **in-memory SQLite database** (created and
disposed per test — no server needed):

| Test | What you must implement |
| --- | --- |
| `Context_MapsProductTable` | `DbSet<Product>` + options constructor |
| `CheapProducts_FiltersAndSorts` | LINQ Where → OrderBy → Select |
| `TotalStock_SumsInventory` | `Sum` aggregate |
| `Restock_UpdatesAndPersists` | Tracked update + `SaveChanges` |
| `RemoveProduct_DeletesAndPersists` | Delete + `SaveChanges` |
| `CountByCategory_GroupsResults` | `GroupBy` → `ToDictionary` |

## Topics covered

- Defining entity models
- Creating a `DbContext`
- Querying with LINQ

## How to run

```bash
dotnet test
```

## Next steps

Once all tests pass, proceed to [Course 4](../Course%204%20-%20Middleware%20and%20Dependency%20Injection/Readme.md).
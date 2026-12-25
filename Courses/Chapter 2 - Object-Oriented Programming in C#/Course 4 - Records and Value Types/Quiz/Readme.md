# Course 4 - Records and Value Types: Quiz

## How the quiz works

This folder contains an xUnit test project. Each test verifies your understanding of records and value types.

## Your task

1. Open `Geometry.cs` — three type definitions with TODOs (convert `Point` to a record, finish `Color`, convert `Temperature` to a struct)
2. Read `GeometryTests.cs` to understand the exact expected behavior
3. Run `dotnet test` from this directory to verify your answers

## What the tests check

| Test | What you must implement |
| --- | --- |
| `Point_ValueEquality` | Record value-based equality (`==`, `Equals`) |
| `Point_DifferentValuesNotEqual` | Same, negative case |
| `Point_WithCreatesModifiedCopy` | `with` expression + init-only properties |
| `Color_ToStringFormatsRgb` | Record with custom `ToString` |
| `Temperature_ValueTypeCopiesOnAssignment` | `struct` copy semantics |
| `Temperature_StructsCompareByValue` | Free value equality on structs |

## Topics covered

- Defining and using records
- Value types vs reference types
- Equality semantics

## How to run

```bash
dotnet test
```

## Next steps

Once all tests pass, build the [Chapter Final Project](../Final%20Project/Readme.md).
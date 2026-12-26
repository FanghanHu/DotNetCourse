# Chapter 3 Final Project - Data Processor Quiz

## Project overview

This is the **final test** for Chapter 3. It combines everything you've learned:

- Generics (Course 1)
- LINQ (Course 2)
- Async/await (Course 3)
- Exception handling (Course 4)

Instead of building a console app from scratch, you'll fill in the missing code for a **Data Processor** — the validation, processing, and reporting pipeline described above. Your job is to make the tests pass.

## How it works

This project uses a **test-driven** approach:

1. **Read the tests** in `DataProcessorTests.cs` to understand what each method should do
2. **Fill in the stubs** in `Processor.cs` — each method currently throws `NotImplementedException`
3. **Run the tests** with `dotnet test` to check your work
4. **Repeat** until all tests pass

The data model (generic `DataRecord<T>` class and the custom `DataProcessingException`) is already defined in `DataRecord.cs` — read it first.

## Requirements

### Data model (already provided)

- A generic `DataRecord<T>` class (constrained to `IComparable<T>`) with `Id`, `Value`, and `Timestamp`
- A custom `DataProcessingException` that carries the offending record's `RecordId`
- A `Stats` record (`Count`, nullable `Min`/`Max`, `Average`) defined in `Processor.cs`

### Methods to implement

1. **ValidateRecord** — throw `DataProcessingException` when a record's value is negative
2. **ValidateAll** — validate every record; skip invalid ones (catch per record, never let the exception escape)
3. **AboveThreshold** — filter records strictly greater than a threshold, sorted descending (use `CompareTo`, not `>`)
4. **BuildStats** — compute count/min/max/average; return nulls and zeros for empty lists instead of throwing
5. **LoadAsync** — simulate I/O with `await Task.Delay(...)`, then return the data

## Files

- `DataProcessor/DataRecord.cs` — the data model (read this first!)
- `DataProcessor/Processor.cs` — **your task**: fill in the stub methods
- `DataProcessor/DataProcessorTests.cs` — the tests that verify your work (don't modify!)

## How to run the tests

```bash
cd DataProcessor
dotnet test
```

All five tests must pass. The tests will fail with `NotImplementedException` until you fill in the stubs.

## Learning objectives

By completing this project, you will have practiced:

- Using generics with constraints (`where T : IComparable<T>`)
- Writing LINQ queries to filter, sort, and aggregate collections
- Using `async`/`await` for simulated I/O
- Creating and handling custom exceptions
- Combining multiple advanced C# concepts

## Next steps

After completing this project, you are ready for [Chapter 4 - Building Web APIs with ASP.NET Core](../Chapter%204%20-%20Building%20Web%20APIs%20with%20ASP.NET%20Core/Readme.md).
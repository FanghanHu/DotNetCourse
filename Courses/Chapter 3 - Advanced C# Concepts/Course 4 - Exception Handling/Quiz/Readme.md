# Course 4 - Exception Handling: Quiz

## How the quiz works

This folder contains an xUnit test project. Each test verifies your understanding of exception handling.

## Your task

1. Open `Errors.cs` — you will find six TODOs (a custom exception plus five methods)
2. Read `ErrorsTests.cs` to understand the exact expected behavior
3. Run `dotnet test` from this directory to verify your answers

## What the tests check

| Test | What you must implement |
| --- | --- |
| `InsufficientFunds_CarriesTypedData` | Custom exception deriving from `Exception` with typed data |
| `Withdraw_ThrowsWhenInsufficient` | Throwing a custom exception + happy path |
| `ParseSafely_ReturnsNullForInvalidInput` | try/catch (or `int.TryParse`) |
| `WithFinally_RunsFinallyEvenOnThrow` | `finally` always runs |
| `Classify_UsesExceptionFilters` | `when` exception filters |
| `RethrowSame_PreservesExceptionIdentity` | Bare `throw;` re-throw |

## Topics covered

- `try`/`catch`/`finally`
- Throwing exceptions
- Custom exception types

## How to run

```bash
dotnet test
```

## Next steps

Once all tests pass, build the [Chapter Final Project](../Final%20Project/Readme.md).
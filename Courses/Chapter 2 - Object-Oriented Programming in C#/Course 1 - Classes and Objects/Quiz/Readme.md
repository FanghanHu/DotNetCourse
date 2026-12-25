# Course 1 - Classes and Objects: Quiz

## How the quiz works

This folder contains an xUnit test project. Each test verifies your understanding of classes and objects.

## Your task

1. Open `BankAccount.cs` — you will find six TODOs describing what to write
2. Read `BankAccountTests.cs` to understand the exact expected behavior
3. Fill in the properties and methods (replace the stubs)
4. Run `dotnet test` from this directory to verify your answers

## What the tests check

| Test | What you must implement |
| --- | --- |
| `Constructor_SetsInitialState` | Properties + constructor wiring |
| `Deposit_IncreasesBalance` | A `void` method mutating state |
| `Withdraw_DecreasesBalanceAndReturnsTrue` | A method with a `bool` return |
| `IsOverdrawn_ReflectsBalance` | A computed, expression-bodied property |
| `Statement_FormatsBalance` | String interpolation with `:F2` formatting |
| `Owner_SupportsObjectInitializer` | Public setters enabling object initializers |

## Topics covered

- Defining classes with properties and methods
- Using constructors and object initializers
- Calling methods on instances

## How to run

```bash
dotnet test
```

## Next steps

Once all tests pass, proceed to [Course 2](../Course%202%20-%20Inheritance%20and%20Polymorphism/Readme.md).
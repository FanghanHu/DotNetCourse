# Course 2 - Inheritance and Polymorphism: Quiz

## How the quiz works

This folder contains an xUnit test project. Each test verifies your understanding of inheritance.

## Your task

1. Open `Shapes.cs` — the base `Shape` class is given; derive `Circle` and `Rectangle` from it following the TODOs
2. Read `ShapeTests.cs` to understand the exact expected behavior
3. Run `dotnet test` from this directory to verify your answers

## What the tests check

| Test | What you must implement |
| --- | --- |
| `Describe_UsesPolymorphicDispatch` | `override` + virtual dispatch through `List<Shape>` |
| `Describe_BaseClassReturnsName` | Base behavior preserved for plain `Shape` |
| `Area_CalculatesPerShape` | Overridden math per derived class |
| `Name_IsSetByBaseConstructor` | `: base(name)` constructor chaining |
| `Describe_WorksThroughBaseReference` | Upcasting to the base type |
| `DerivedClasses_ExposeOwnProperties` | Derived-only members (`Radius`, `Width`, `Height`) |

## Topics covered

- Base and derived classes
- `virtual` and `override` methods
- Polymorphism

## How to run

```bash
dotnet test
```

## Next steps

Once all tests pass, proceed to [Course 3](../Course%203%20-%20Interfaces%20and%20Abstract%20Classes/Readme.md).
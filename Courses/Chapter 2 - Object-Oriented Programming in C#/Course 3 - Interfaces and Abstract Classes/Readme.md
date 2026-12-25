# Course 3 - Interfaces and Abstract Classes

## What this course teaches

Interfaces define contracts that classes must implement. Abstract classes provide a partial implementation. This course covers when to use each and how they enable polymorphism and dependency inversion.

By the end of this course, you will:

- Define interfaces with `interface IFoo`
- Implement interfaces with `: IFoo`
- Create abstract classes with `abstract` methods
- Understand when to use interfaces vs abstract classes

## Key concepts

| Concept | JavaScript equivalent | Notes |
| --- | --- | --- |
| `interface` | TypeScript `interface` | C# interfaces are enforced at compile time |
| `abstract class` | — | Cannot be instantiated; provides partial implementation |
| Implementation | `implements` (TypeScript) | Same concept, but C# is statically enforced |

## Example project

The `Example/` folder contains a console application that demonstrates:

1. An `IDrawable` interface with a `Draw()` method
2. Multiple classes implementing the interface (`Circle`, `Square`)
3. An abstract `Shape` base class with shared functionality

Run it with:

```bash
dotnet run
```

## Quiz

The `Quiz/` folder contains an xUnit test project. You will fill in code to:

- Define and implement interfaces
- Create abstract classes

Run the quiz with:

```bash
dotnet test
```

## Prerequisites

- Completion of [Course 2](../Course%202%20-%20Inheritance%20and%20Polymorphism/Readme.md)

## Next steps

After completing this course, move on to [Course 4 - Records and Value Types](../Course%204%20-%20Records%20and%20Value%20Types/Readme.md).
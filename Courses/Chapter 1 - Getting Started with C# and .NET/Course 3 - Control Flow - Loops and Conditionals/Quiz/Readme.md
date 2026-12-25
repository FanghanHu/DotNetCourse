# Course 3 - Control Flow - Loops and Conditionals: Quiz

## How the quiz works

This folder contains an xUnit test project. Each test verifies your understanding of control flow.

## Your task

1. Open `ControlFlow.cs` — you will find six stubbed methods marked with `TODO` comments
2. Read `ControlFlowTests.cs` to understand exactly what each method must do
3. Replace each `throw new NotImplementedException();` with working code
4. Run `dotnet test` from this directory to verify your answers

## What the tests check

| Test | What you must implement |
| --- | --- |
| `GradeScore_ReturnsCorrectLetter` | `if`/`else if`/`else` chains |
| `DayType_ClassifiesDays` | Switch expressions with `=>` arms |
| `SumTo_AddsOneThroughN` | `for` loop with an accumulator |
| `CountEven_CountsEvensInArray` | `foreach` loop + modulo |
| `HalveUntilSmall_CountsDivisions` | `while` loop with integer division |
| `DescribeNumber_UsesPatternMatching` | `is` pattern matching / relational patterns |

## Topics covered

- `if`/`else` and `switch` statements
- `for`, `foreach`, and `while` loops
- Pattern matching with `switch` expressions

## How to run

```bash
dotnet test
```

## Next steps

Once all tests pass, proceed to [Course 4](../Course%204%20-%20Collections%20and%20Arrays/Readme.md).
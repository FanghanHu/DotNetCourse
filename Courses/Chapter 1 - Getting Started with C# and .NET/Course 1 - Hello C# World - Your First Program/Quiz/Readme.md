# Course 1 - Hello C# World - Your First Program: Quiz

## How the quiz works

This folder contains an xUnit test project with stubbed code. Each test verifies that you have correctly implemented a concept from the course.

## Your task

1. Open `HelloWorld.cs` — you will find three stubbed methods marked with `TODO` comments
2. Read `HelloWorldTests.cs` to understand exactly what each method must return
3. Replace each `throw new NotImplementedException();` with working code
4. Run `dotnet test` from this directory to verify your answers

## What the tests check

| Test | What you must implement |
| --- | --- |
| `Greet_ReturnsExpectedMessage` | `Greet(name)` returns `"Hello, Alice!"` for `"Alice"` |
| `Greet_WorksForAnyName` | `Greet` works with any name (like a pure function) |
| `Add_ReturnsSumOfTwoNumbers` | `Add(a, b)` returns the sum of two integers |
| `FormatSum_FormatsEquationAsString` | `FormatSum(2, 3)` returns `"2 + 3 = 5"` — combine math and string interpolation |

## Rules

- Do not modify the test assertions — only fill in the stubbed code
- All tests must pass for you to complete this course
- If a test fails, read the error message and adjust your code

## How to run the quiz

```bash
dotnet test
```

To run a single test:

```bash
dotnet test --filter "FullyQualifiedName~YourTestName"
```

## Tips

- Read the test code (`HelloWorldTests.cs`) to understand what it expects
- Check the [Example project](../Example/Readme.md) if you need a hint — `Greet` and `FormatSum` use string interpolation, which is explained there
- Use `dotnet build` to check for syntax errors without running tests
- `dotnet test` re-runs every time you save — you can also run a single test:
  `dotnet test --filter "FullyQualifiedName~Add_ReturnsSumOfTwoNumbers"`

## Next steps

Once all tests pass, return to the [course readme](../Readme.md) and proceed to [Course 2](../Course%202%20-%20Variables%20and%20Data%20Types/Readme.md).
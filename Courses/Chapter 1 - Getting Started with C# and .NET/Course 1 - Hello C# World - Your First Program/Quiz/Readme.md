# Course 1 - Hello C# World - Your First Program: Quiz

## How the quiz works

This folder contains an xUnit test project with stubbed code. Each test verifies that you have correctly implemented a concept from the course.

## Your task

1. Open the test project in your editor
2. Look for `// TODO` comments indicating where you need to fill in code
3. Complete the code so that all tests pass
4. Run `dotnet test` from this directory to verify your answers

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

- Read the test code to understand what it expects
- Check the [Example project](../Example/Readme.md) if you need a hint
- Use `dotnet build` to check for syntax errors without running tests

## Next steps

Once all tests pass, return to the [course readme](../Readme.md) and proceed to [Course 2](../Course%202%20-%20Variables%20and%20Data%20Types/Readme.md).
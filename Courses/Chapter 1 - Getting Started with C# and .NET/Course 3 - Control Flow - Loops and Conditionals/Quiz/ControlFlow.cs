// ============================================================================
// YOUR TASK: fill in the missing code in each stub below.
// ============================================================================
// Each method body is just `throw new NotImplementedException();` — a
// placeholder. Replace it with real code so the method returns the value
// the tests expect. Read `ControlFlowTests.cs` for the exact requirements.
//
// When you think you're done, run:
//
//     dotnet test
//
// All six tests must pass. Good luck!
// ============================================================================

namespace Quiz;

public static class ControlFlow
{
    // TODO #1: Return the letter grade for `score`:
    //   90 or above → "A", 80-89 → "B", 70-79 → "C", below 70 → "F".
    // Use if / else if / else.
    public static string GradeScore(int score)
    {
        throw new NotImplementedException();
    }

    // TODO #2: Return "weekday" for "Monday"–"Friday" and "weekend" for
    // "Saturday"/"Sunday". Use a switch EXPRESSION with `=>` arms.
    public static string DayType(string day)
    {
        throw new NotImplementedException();
    }

    // TODO #3: Return the sum of all integers from 1 to `n` inclusive.
    // Use a `for` loop and an accumulator variable.
    public static int SumTo(int n)
    {
        throw new NotImplementedException();
    }

    // TODO #4: Return how many values in `numbers` are even.
    // Use `foreach` and the modulo operator `%`.
    public static int CountEven(int[] numbers)
    {
        throw new NotImplementedException();
    }

    // TODO #5: Repeatedly divide `n` by 2 using integer division until the
    // value is 1 or less. Return how many divisions it took.
    // Example: 16 → 8 → 4 → 2 → 1 is 4 divisions. Use a `while` loop.
    public static int HalveUntilSmall(int n)
    {
        throw new NotImplementedException();
    }

    // TODO #6: Return "zero", "positive", or "negative" for `n`.
    // Use pattern matching with `is` (e.g., `n is 0`, `n is > 0`).
    public static string DescribeNumber(int n)
    {
        throw new NotImplementedException();
    }
}
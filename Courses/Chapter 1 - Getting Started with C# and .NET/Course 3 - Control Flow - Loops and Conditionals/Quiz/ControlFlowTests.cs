// ============================================================================
// Course 3 Quiz — Control Flow: Loops and Conditionals
// ============================================================================
// Your job: implement the stubbed methods in `ControlFlow.cs` so that the
// tests below pass. Run `dotnet test` after each change to check your work.
//
// Hints:
//   - The Example project's `Program.cs` shows every concept you need.
//   - Do NOT modify the test assertions — only fill in `ControlFlow.cs`.
// ============================================================================

namespace Quiz;

public class ControlFlowTests
{
    // ----------------------------------------------------------------------------
    // Test 1: if / else if / else
    // ----------------------------------------------------------------------------
    // GradeScore(score) returns "A" for 90+, "B" for 80-89, "C" for 70-79,
    // and "F" below 70.
    [Fact]
    public void GradeScore_ReturnsCorrectLetter()
    {
        Assert.Equal("A", ControlFlow.GradeScore(95));
        Assert.Equal("B", ControlFlow.GradeScore(85));
        Assert.Equal("C", ControlFlow.GradeScore(72));
        Assert.Equal("F", ControlFlow.GradeScore(40));
    }

    // ----------------------------------------------------------------------------
    // Test 2: switch expression
    // ----------------------------------------------------------------------------
    // DayType(day) returns "weekday" for Monday–Friday and "weekend" for
    // Saturday/Sunday. Use a switch expression with `=>` arms.
    [Fact]
    public void DayType_ClassifiesDays()
    {
        Assert.Equal("weekday", ControlFlow.DayType("Monday"));
        Assert.Equal("weekday", ControlFlow.DayType("Friday"));
        Assert.Equal("weekend", ControlFlow.DayType("Saturday"));
        Assert.Equal("weekend", ControlFlow.DayType("Sunday"));
    }

    // ----------------------------------------------------------------------------
    // Test 3: for loop
    // ----------------------------------------------------------------------------
    // SumTo(n) returns 1 + 2 + ... + n (e.g., SumTo(4) = 10).
    // Use a `for` loop with an accumulator variable.
    [Fact]
    public void SumTo_AddsOneThroughN()
    {
        Assert.Equal(10, ControlFlow.SumTo(4));
        Assert.Equal(1, ControlFlow.SumTo(1));
        Assert.Equal(55, ControlFlow.SumTo(10));
    }

    // ----------------------------------------------------------------------------
    // Test 4: foreach loop
    // ----------------------------------------------------------------------------
    // CountEven(numbers) returns how many values in the array are even.
    // Use `foreach` (like JavaScript's `for...of`) and the `%` operator.
    [Fact]
    public void CountEven_CountsEvensInArray()
    {
        int[] data = { 1, 2, 3, 4, 5, 6 };
        Assert.Equal(3, ControlFlow.CountEven(data));

        int[] none = { 1, 3, 5 };
        Assert.Equal(0, ControlFlow.CountEven(none));
    }

    // ----------------------------------------------------------------------------
    // Test 5: while loop
    // ----------------------------------------------------------------------------
    // HalveUntilSmall(n) keeps dividing n by 2 (integer division!) until the
    // result is 1 or less, and returns how many divisions it took.
    // Example: HalveUntilSmall(16) → 4 divisions (16→8→4→2→1).
    [Fact]
    public void HalveUntilSmall_CountsDivisions()
    {
        Assert.Equal(4, ControlFlow.HalveUntilSmall(16));
        Assert.Equal(0, ControlFlow.HalveUntilSmall(1));
        Assert.Equal(1, ControlFlow.HalveUntilSmall(2));
    }

    // ----------------------------------------------------------------------------
    // Test 6: pattern matching with `is`
    // ----------------------------------------------------------------------------
    // DescribeNumber(n) returns "zero", "positive", or "negative".
    // Use pattern matching: `n is 0`, `n is > 0`, etc.
    [Fact]
    public void DescribeNumber_UsesPatternMatching()
    {
        Assert.Equal("zero", ControlFlow.DescribeNumber(0));
        Assert.Equal("positive", ControlFlow.DescribeNumber(5));
        Assert.Equal("negative", ControlFlow.DescribeNumber(-3));
    }
}
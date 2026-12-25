// ============================================================================
// Course 1 Quiz — Hello, World!
// ============================================================================
// Your job: implement the stubbed methods in `HelloWorld.cs` so that the
// tests below pass. Run `dotnet test` after each change to check your work.
//
// Hints:
//   - The Example project's `Program.cs` shows every concept you need.
//   - Do NOT modify the test assertions — only fill in `HelloWorld.cs`.
// ============================================================================

namespace Quiz;

public class HelloWorldTests
{
    // ----------------------------------------------------------------------------
    // Test 1: Greeting
    // ----------------------------------------------------------------------------
    // Greet("Alice") must return "Hello, Alice!" — note the comma after Hello,
    // the space, and the exclamation mark. Exact characters matter!
    [Fact]
    public void Greet_ReturnsExpectedMessage()
    {
        string result = HelloWorld.Greet("Alice");

        Assert.Equal("Hello, Alice!", result);
    }

    // ----------------------------------------------------------------------------
    // Test 2: Greeting works for any name
    // ----------------------------------------------------------------------------
    // The same method must work with different input — like a pure function.
    [Fact]
    public void Greet_WorksForAnyName()
    {
        Assert.Equal("Hello, Bob!", HelloWorld.Greet("Bob"));
        Assert.Equal("Hello, World!", HelloWorld.Greet("World"));
    }

    // ----------------------------------------------------------------------------
    // Test 3: A simple addition
    // ----------------------------------------------------------------------------
    // Add(a, b) must return the sum of the two numbers.
    // In C#, `+` between two integers adds them (same as JavaScript), but
    // remember: C# `int` is a 32-bit integer, like a strict `number` without
    // JavaScript's floating-point surprises.
    [Fact]
    public void Add_ReturnsSumOfTwoNumbers()
    {
        Assert.Equal(5, HelloWorld.Add(2, 3));
        Assert.Equal(0, HelloWorld.Add(-1, 1));
    }

    // ----------------------------------------------------------------------------
    // Test 4: Combine everything — string interpolation
    // ----------------------------------------------------------------------------
    // FormatSum(2, 3) must return "2 + 3 = 5".
    // This is where you combine math AND text. Look up string interpolation
    // (`$"..."`) in the Example project — it's the closest thing C# has to
    // JavaScript template literals.
    [Fact]
    public void FormatSum_FormatsEquationAsString()
    {
        Assert.Equal("2 + 3 = 5", HelloWorld.FormatSum(2, 3));
        Assert.Equal("10 + 20 = 30", HelloWorld.FormatSum(10, 20));
    }
}
// ============================================================================
// Course 2 Quiz — Variables and Data Types
// ============================================================================
// Your job: implement the stubbed methods in `TypeBasics.cs` so that the
// tests below pass. Run `dotnet test` after each change to check your work.
//
// Hints:
//   - The Example project's `Program.cs` shows every concept you need.
//   - Do NOT modify the test assertions — only fill in `TypeBasics.cs`.
// ============================================================================

namespace Quiz;

public class TypeBasicsTests
{
    // ----------------------------------------------------------------------------
    // Test 1: Integer division truncates
    // ----------------------------------------------------------------------------
    // In C#, `int / int` produces an `int` and DROPS the remainder.
    // DivideInts(7, 2) must return 3 — not 3.5 like JavaScript would give.
    [Fact]
    public void DivideInts_TruncatesRemainder()
    {
        Assert.Equal(3, TypeBasics.DivideInts(7, 2));
        Assert.Equal(5, TypeBasics.DivideInts(10, 2));
    }

    // ----------------------------------------------------------------------------
    // Test 2: Floating-point division keeps the fraction
    // ----------------------------------------------------------------------------
    // DivideDoubles(7, 2) must return 3.5.
    // Hint: convert at least one operand to `double` before dividing.
    [Fact]
    public void DivideDoubles_KeepsFraction()
    {
        Assert.Equal(3.5, TypeBasics.DivideDoubles(7, 2));
        Assert.Equal(2.5, TypeBasics.DivideDoubles(5, 2));
    }

    // ----------------------------------------------------------------------------
    // Test 3: Modulo — the remainder operator
    // ----------------------------------------------------------------------------
    // IsEven(n) must return true when n is divisible by 2 (remainder 0).
    // Hint: `%` gives the remainder, and `==` compares values.
    [Fact]
    public void IsEven_DetectsEvenNumbers()
    {
        Assert.True(TypeBasics.IsEven(4));
        Assert.True(TypeBasics.IsEven(0));
        Assert.False(TypeBasics.IsEven(7));
    }

    // ----------------------------------------------------------------------------
    // Test 4: Value types are copied, not shared
    // ----------------------------------------------------------------------------
    // CopyValue(n) must take an int, add 100 to the COPY, and return the copy —
    // without changing the caller's variable. C# passes value types by value,
    // so the original is automatically safe. This test proves you understand
    // that reassigning the parameter does NOT affect the caller.
    [Fact]
    public void CopyValue_DoesNotAffectOriginal()
    {
        int original = 5;
        int result = TypeBasics.CopyValue(original);

        Assert.Equal(105, result);
        Assert.Equal(5, original); // the original must be untouched
    }

    // ----------------------------------------------------------------------------
    // Test 5: Reference types share data
    // ----------------------------------------------------------------------------
    // BumpFirst(array) must modify the FIRST element of the array in place
    // (add 10 to it). Because arrays are reference types, the caller's array
    // will see the change — no return value needed.
    [Fact]
    public void BumpFirst_ModifiesArrayInPlace()
    {
        int[] data = new int[] { 1, 2, 3 };
        TypeBasics.BumpFirst(data);

        Assert.Equal(11, data[0]); // modified through the shared reference
        Assert.Equal(2, data[1]);  // other elements untouched
    }

    // ----------------------------------------------------------------------------
    // Test 6: String interpolation
    // ----------------------------------------------------------------------------
    // Describe(name, age) must return "Alice is 30 years old." using string
    // interpolation ($"..."). Exact wording matters.
    [Fact]
    public void Describe_UsesStringInterpolation()
    {
        Assert.Equal("Alice is 30 years old.", TypeBasics.Describe("Alice", 30));
        Assert.Equal("Bob is 7 years old.", TypeBasics.Describe("Bob", 7));
    }
}
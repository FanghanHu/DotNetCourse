// ============================================================================
// YOUR TASK: fill in the missing code in each stub below.
// ============================================================================
// Each method body is just `throw new NotImplementedException();` — a
// placeholder. Replace it with real code so the method returns the value
// the tests expect. Read `TypeBasicsTests.cs` for the exact requirements.
//
// When you think you're done, run:
//
//     dotnet test
//
// All six tests must pass. Good luck!
// ============================================================================

namespace Quiz;

public static class TypeBasics
{
    // TODO #1: Return the result of dividing `a` by `b` as an integer.
    // Remember: int / int truncates in C# (7 / 2 is 3, not 3.5).
    public static int DivideInts(int a, int b)
    {
        throw new NotImplementedException();
    }

    // TODO #2: Return the result of dividing `a` by `b` as a double
    // (7 and 2 should give 3.5). Hint: convert one operand to `double` first.
    public static double DivideDoubles(int a, int b)
    {
        throw new NotImplementedException();
    }

    // TODO #3: Return true if `n` is even, false otherwise.
    // Hint: use the modulo operator `%` and compare with 0.
    public static bool IsEven(int n)
    {
        throw new NotImplementedException();
    }

    // TODO #4: Add 100 to `n` and return the result. Do NOT try to change
    // the caller's variable — value types are copied, so `n` is already
    // a private copy. Just compute and return.
    public static int CopyValue(int n)
    {
        throw new NotImplementedException();
    }

    // TODO #5: Add 10 to the FIRST element (index 0) of `numbers`.
    // The change must be visible to the caller — arrays are reference types,
    // so modifying `numbers` here modifies the caller's array too.
    // This method returns nothing (void).
    public static void BumpFirst(int[] numbers)
    {
        throw new NotImplementedException();
    }

    // TODO #6: Return a sentence like "Alice is 30 years old." using the
    // `name` and `age` parameters. Hint: string interpolation ($"...").
    public static string Describe(string name, int age)
    {
        throw new NotImplementedException();
    }
}
// ============================================================================
// YOUR TASK: fill in the missing code in each stub below.
// ============================================================================
// A "stub" is a method signature with no implementation — notice the body is
// just `{ throw new NotImplementedException(); }`. That is a placeholder C#
// uses to say "this method exists but isn't written yet."
//
// Replace each `throw` line with real code so the method returns the value
// the tests expect. Read the test file (HelloWorldTests.cs) for the exact
// requirements — comments there describe what each method must do.
//
// When you think you're done, run:
//
//     dotnet test
//
// All four tests must pass. Good luck!
// ============================================================================

namespace Quiz;

public static class HelloWorld
{
    // TODO #1: Return the string "Hello, {name}!" where {name} is replaced
    // with the value of the `name` parameter.
    // Hint: look at string interpolation in the Example project's Program.cs.
    public static string Greet(string name)
    {
        throw new NotImplementedException();
    }

    // TODO #2: Return the sum of the two numbers `a` and `b`.
    // Hint: in C#, `+` between two `int` values adds them, like JavaScript.
    public static int Add(int a, int b)
    {
        throw new NotImplementedException();
    }

    // TODO #3: Return a single string in the form "{a} + {b} = {sum}",
    // for example FormatSum(2, 3) should return "2 + 3 = 5".
    // Hint: you can call Add(...) from inside this method, and you'll need
    // string interpolation to mix numbers into text.
    public static string FormatSum(int a, int b)
    {
        throw new NotImplementedException();
    }
}
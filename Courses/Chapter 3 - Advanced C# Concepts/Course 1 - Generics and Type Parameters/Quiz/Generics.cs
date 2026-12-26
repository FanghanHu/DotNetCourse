// ============================================================================
// YOUR TASK: implement the generic members below - SIGNATURES INCLUDED.
// ============================================================================
// Unlike a fill-in-the-body quiz, most signatures here are BLANKS (shown as
// ___). Writing the signature IS the lesson: you must declare the type
// parameter (<T>) AND the constraint (`where T : ...`) yourself. Replace
// each ___ with real code until the project compiles and the tests pass.
//
// `GenericsTests.cs` shows exactly how each member is CALLED - the call
// sites tell you the argument types and return type, but the type parameter
// names and constraints are yours to choose.
//
// Hint: if you get a COMPILE error (not a test failure) about a missing
// constraint or type parameter, that's the quiz working - the compiler
// enforcing generic rules is exactly what this course teaches.
//
// When you think you're done, run:
//
//     dotnet test
//
// All six tests must pass. Good luck!
// ============================================================================

using System.Text;

namespace Quiz;

public static class Generics
{
    // TODO #1: Declare and implement `FirstOf` - a generic method that takes
    // two values of the SAME type and returns the FIRST one.
    //   - It's called like: Generics.FirstOf(1, 2) and Generics.FirstOf("x", "y")
    //   - No constraint is needed: any type works.
    public static ___ FirstOf<___>(___ first, ___ second)
    {
        throw new NotImplementedException();
    }

    // TODO #2: Declare and implement `Largest` - a generic method that takes
    // an array and returns the largest item.
    //   - It's called like: Generics.Largest(new[] { 3, 9, 1 })
    //   - To compare items you'll call CompareTo on them - which only compiles
    //     if you add the right constraint. Find which interface declares
    //     CompareTo (the Example project uses it).
    public static ___ Largest<___>(___[] items) where ___ : ___
    {
        throw new NotImplementedException();
    }

    // TODO #5: Declare and implement `Map` - a generic method with TWO type
    // parameters that applies a conversion function to every item.
    //   - It's called like: Generics.Map(numbers, n => $"#{n}")
    //     where numbers is int[] and the result is string[].
    //   - The converter is a delegate type: Func<TIn, TOut> means "a function
    //     taking TIn and returning TOut" (like a typed JS callback).
    public static ___[] Map<___, ___>(___[] items, Func<___, ___> converter)
    {
        throw new NotImplementedException();
    }

    // TODO #6: Declare and implement `Sum` - a generic method that adds up
    // all items in an array.
    //   - It's called like: Generics.Sum(new[] { 1, 2, 3 }) and Generics.Sum(doubles)
    //   - To use the + operator and a zero value on an UNKNOWN numeric type,
    //     T needs a numeric constraint - INumber<T> from System.Numerics is
    //     one option (the Example project shows the pattern).
    public static ___ Sum<___>(___[] items) where ___ : ___
    {
        throw new NotImplementedException();
    }
}

// ----------------------------------------------------------------------------
// TODO #3: Declare AND complete the generic class `Pair<T>` from scratch:
//   - Declare the class with a type parameter (it's used like Pair<int>)
//   - Add read-only properties First and Second of type T
//   - Add a constructor Pair(T first, T second) that assigns them
//   - Override ToString() to return "{First}/{Second}" (e.g. "1/2")
//   No constraint is needed here.
// ----------------------------------------------------------------------------
public class ___<___>
{
    // TODO: declare the First and Second properties here.

    // TODO: declare the constructor here.

    public override string ToString()
    {
        throw new NotImplementedException();
    }
}

// ----------------------------------------------------------------------------
// TODO #4: Declare AND complete the generic class `Factory<T>` from scratch:
//   - Declare the STATIC class with a type parameter (it's used like
//     Factory<StringBuilder>)
//   - It needs a constraint that makes `new T()` legal inside Create() -
//     find the constraint that guarantees a parameterless constructor
//   - Create() must return a new instance of T
// ----------------------------------------------------------------------------
public static class ___<___> where ___ : ___
{
    // TODO: declare and implement Create() here - it must return a new
    // instance of T (a static method, since the class is static).
}

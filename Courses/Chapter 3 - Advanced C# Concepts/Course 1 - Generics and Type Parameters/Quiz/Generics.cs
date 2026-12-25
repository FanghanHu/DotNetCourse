// ============================================================================
// YOUR TASK: implement the generic members below.
// ============================================================================
// Read `GenericsTests.cs` for the exact expected behavior. Each TODO tells
// you what to write; the constraint keywords (`where T : ...`) are the
// heart of this course.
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
    // TODO #1: Implement FirstOf<T>(T first, T second) — return the first
    // argument. No constraint needed: any type works.
    public static T FirstOf<T>(T first, T second)
    {
        throw new NotImplementedException();
    }

    // TODO #2: Implement Largest<T>(T[] items) — return the largest item.
    // The constraint `where T : IComparable<T>` (already in place) lets you
    // call CompareTo; loop and track the largest so far.
    public static T Largest<T>(T[] items) where T : IComparable<T>
    {
        throw new NotImplementedException();
    }

    // TODO #5: Implement Map<TIn, TOut>(TIn[] items, Func<TIn, TOut> converter)
    // — apply the converter function to every item and return the results
    // as a TOut[]. (Like JavaScript's array.map; Func<TIn, TOut> is a
    // delegate — C#'s typed function.)
    public static TOut[] Map<TIn, TOut>(TIn[] items, Func<TIn, TOut> converter)
    {
        throw new NotImplementedException();
    }

    // TODO #6: Implement Sum<T>(T[] items) — add up all items.
    // The constraint `where T : System.Numerics.INumber<T>` guarantees
    // T.Zero and the + operator exist for numeric types (int, double, ...).
    public static T Sum<T>(T[] items) where T : System.Numerics.INumber<T>
    {
        throw new NotImplementedException();
    }
}

// ----------------------------------------------------------------------------
// TODO #3: Complete the generic class Pair<T>:
//   - the First and Second properties are stubbed — keep them, but make
//     the constructor actually assign the parameters to them
//   - override ToString() to return "{First}/{Second}"
// ----------------------------------------------------------------------------
public class Pair<T>
{
    public T First { get; }
    public T Second { get; }

    public Pair(T first, T second)
    {
        // TODO: assign the parameters to the properties.
        throw new NotImplementedException();
    }

    public override string ToString()
    {
        throw new NotImplementedException();
    }
}

// ----------------------------------------------------------------------------
// TODO #4: Complete the static class Factory<T>:
//   - Create() must return `new T()` — the `where T : new()` constraint
//     (already in place) is what makes `new T()` legal.
// ----------------------------------------------------------------------------
public static class Factory<T> where T : new()
{
    public static T Create()
    {
        throw new NotImplementedException();
    }
}
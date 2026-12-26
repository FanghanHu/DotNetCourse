// ============================================================================
// YOUR TASK: implement the generic members below.
// ============================================================================
// This quiz is about the SIGNATURES, not just the bodies. For each member,
// the TODO describes what it must do — but you must figure out the generic
// parts yourself:
//
//   - Which type parameters to declare (e.g. <T>, or two like <TIn, TOut>)
//   - What constraints to add (`where T : ...`) to make the required
//     operations legal (comparing items, creating instances, doing math)
//   - The parameter and return types
//
// Read `GenericsTests.cs` first: every call site shows exactly how the
// member is used, which tells you what arguments it needs and what it must
// return. The Example project shows the syntax for each concept.
//
// Hint: while you work, the TEST PROJECT may not compile because members
// like `Pair`'s constructor and `Factory`'s Create() don't exist yet — that
// is part of the exercise: read the compile errors and build up the API the
// tests expect, one piece at a time.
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
    // TODO #1: Write a generic method `FirstOf` that takes two values of the
    // same type and returns the first one. No constraint is needed — any
    // type works. See how it's called in FirstOf_ReturnsFirstArgument.
    public static T FirstOf<T>(T first, T second)
    {
        throw new NotImplementedException();
    }

    // TODO #2: Write a generic method `Largest` that takes an array of T and
    // returns the largest item. You'll need to call CompareTo on the items —
    // which only compiles with the right constraint (the interface that
    // declares CompareTo is used in the Example project). Loop through the
    // array and track the largest so far. See Largest_FindsBiggestItem.
    public static T Largest<T>(T[] items) where T : IComparable<T>
    {
        throw new NotImplementedException();
    }

    // TODO #5: Write a generic method `Map` that takes an array of TIn and a
    // converter function, and returns a new array of TOut with the converter
    // applied to every item (like JavaScript's array.map). It needs TWO type
    // parameters and a Func<TIn, TOut> delegate parameter. See
    // Map_ConvertsEveryItem for the call site.
    public static TOut[] Map<TIn, TOut>(TIn[] items, Func<TIn, TOut> converter)
    {
        throw new NotImplementedException();
    }

    // TODO #6: Write a generic method `Sum` that adds up every item in an
    // array of T. Since T is an unknown numeric type, you need a constraint
    // that guarantees a zero value and a + operator — INumber<T> from the
    // System.Numerics namespace provides both (the Example project shows the
    // pattern). See Sum_AddsAllItems.
    public static T Sum<T>(T[] items) where T : System.Numerics.INumber<T>
    {
        throw new NotImplementedException();
    }
}

// ----------------------------------------------------------------------------
// TODO #3: Write a generic class `Pair<T>` that holds two values:
//   - read-only properties First and Second (both of type T)
//   - a constructor Pair(T first, T second) that assigns them
//   - an overridden ToString() returning "{First}/{Second}" (e.g. "1/2")
//   No constraint is needed. See Pair_StoresAndFormatsTwoValues.
// ----------------------------------------------------------------------------
public class Pair<T>
{
    // TODO: declare the First and Second properties here (read-only, type T).

    // TODO: declare the constructor Pair(T first, T second) here and assign
    // the parameters to the properties.

    public override string ToString()
    {
        throw new NotImplementedException();
    }
}

// ----------------------------------------------------------------------------
// TODO #4: Write a STATIC generic class `Factory<T>` with one method:
//   - `Create()`, which returns a brand-new instance of T via `new T()`
//   - `new T()` only compiles if T has the constraint guaranteeing a
//     parameterless constructor — find which constraint that is (the tests
//     call it as Factory<StringBuilder>.Create()).
// ----------------------------------------------------------------------------
public static class Factory<T> where T : new()
{
    // TODO: declare and implement Create() here — it must return a new
    // instance of T via `new T()`.
}
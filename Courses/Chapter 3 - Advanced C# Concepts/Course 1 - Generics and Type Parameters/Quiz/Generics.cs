// ============================================================================
// YOUR TASK: create the generic members below from scratch.
// ============================================================================
// There are NO signatures provided — the TODO comments describe exactly what
// each member must be, including its type parameters, constraints,
// parameters, and return type. You write all of it yourself.
//
// Read `GenericsTests.cs` too: every call site shows how the member is used,
// which confirms what you wrote matches what the tests expect.
//
// While you work, the TEST PROJECT may not compile because the members
// described below don't exist yet — that is part of the exercise. Read the
// compile errors, create the missing members one at a time, and re-run
// `dotnet test` after each addition.
//
// When you think you're done, run:
//
//     dotnet test
//
// All six tests must pass. Good luck!
// ============================================================================

using System.Text;

namespace Quiz;

// ----------------------------------------------------------------------------
// TODO #1: Create a public static class `Generics` containing the four
// generic methods described below (FirstOf, Largest, Map, Sum).
// ----------------------------------------------------------------------------

// ----------------------------------------------------------------------------
// TODO #2: Inside `Generics`, create the method `FirstOf`:
//   - Signature: public static T FirstOf<T>(T first, T second)
//   - Generic method with one type parameter T; no constraint needed.
//   - Takes two values of the same type, returns the FIRST one.
//   - Called as: Generics.FirstOf(1, 2) and Generics.FirstOf("x", "y").
//   - Body: just return `first`.
// ----------------------------------------------------------------------------

// ----------------------------------------------------------------------------
// TODO #3: Inside `Generics`, create the method `Largest`:
//   - Signature: public static T Largest<T>(T[] items) where T : IComparable<T>
//   - The constraint `where T : IComparable<T>` is what makes CompareTo
//     callable on items of an unknown type.
//   - Takes an array, returns the largest item.
//   - Called as: Generics.Largest(new[] { 3, 9, 1 }).
//   - Body: loop through the array, track the largest so far using
//     `item.CompareTo(largest) > 0`, and return it.
// ----------------------------------------------------------------------------

// ----------------------------------------------------------------------------
// TODO #4: Inside `Generics`, create the method `Map`:
//   - Signature: public static TOut[] Map<TIn, TOut>(TIn[] items, Func<TIn, TOut> converter)
//   - TWO type parameters: TIn (the input element type) and TOut (the output
//     element type). No constraints needed.
//   - `Func<TIn, TOut>` is a delegate — "a function taking TIn, returning
//     TOut" (like a typed JS callback).
//   - Takes an array plus a converter function; returns a NEW array of TOut
//     with the converter applied to every item (like JavaScript's array.map).
//   - Called as: Generics.Map(numbers, n => $"#{n}") where numbers is int[]
//     and the result is string[].
//   - Body: allocate a TOut[] of the same length, fill it by calling the
//     converter on each item, and return it.
// ----------------------------------------------------------------------------

// ----------------------------------------------------------------------------
// TODO #5: Inside `Generics`, create the method `Sum`:
//   - Signature: public static T Sum<T>(T[] items) where T : System.Numerics.INumber<T>
//   - The constraint `where T : System.Numerics.INumber<T>` guarantees T has
//     a zero value (`T.Zero`) and supports the + operator (via +=).
//   - Takes an array of numbers, returns their sum.
//   - Called as: Generics.Sum(new[] { 1, 2, 3 }) and Generics.Sum(doubles).
//   - Body: start with `T sum = T.Zero;`, then `sum += item;` in a loop.
// ----------------------------------------------------------------------------

// ----------------------------------------------------------------------------
// TODO #6: Create a public generic class `Pair<T>` (no constraint):
//   - Read-only properties `First` and `Second`, both of type T.
//   - Constructor `public Pair(T first, T second)` that assigns the
//     parameters to the properties.
//   - Override `ToString()` to return "{First}/{Second}" — e.g.
//     `$"{First}/{Second}"` so Pair<int>(1, 2).ToString() is "1/2".
//   - Called as: new Pair<int>(1, 2), then .First, .Second, .ToString().
// ----------------------------------------------------------------------------

// ----------------------------------------------------------------------------
// TODO #7: Create a public STATIC generic class `Factory<T>`:
//   - Constraint: `where T : new()` — this is what makes `new T()` legal.
//   - One method: `public static T Create()` that returns `new T()`.
//   - Called as: Factory<StringBuilder>.Create().
// ----------------------------------------------------------------------------
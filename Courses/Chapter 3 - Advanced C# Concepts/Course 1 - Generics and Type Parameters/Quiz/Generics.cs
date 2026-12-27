// ============================================================================
// YOUR TASK: create the generic members below from scratch.
// ============================================================================
// This file contains NO code — only TODO comments. Each comment describes one
// member you must create: its name, what it does, how the tests call it, and
// hints about the concepts involved. The exact syntax (type parameters,
// constraints, parameter and return types) is for you to figure out — that
// IS the lesson of this course.
//
// Resources while you work:
//   - `GenericsTests.cs` shows every call site, which tells you the member
//     names, arguments, and expected results.
//   - The Example project (`../Example/Program.cs`) demonstrates the syntax
//     for each concept: generic methods, constraints, delegates, and
//     generic classes.
//
// While you work, the TEST PROJECT may not compile because the members
// described below don't exist yet — that is part of the exercise. Read the
// compile errors, create the missing members one at a time, and re-run
// `dotnet test` after each addition. If an operation inside a method won't
// compile, the compiler error usually tells you which constraint T is
// missing.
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
// TODO #1: Create a public static class named `Generics` to hold the four
// generic methods described below (FirstOf, Largest, Map, Sum).
// ----------------------------------------------------------------------------

// ----------------------------------------------------------------------------
// TODO #2: Inside `Generics`, create a method named `FirstOf` that takes two
// values of the same type and returns the first one. No constraint is
// needed — any type works, from int to string.
//   - Tests call it as: Generics.FirstOf(1, 2) → 1
//                      Generics.FirstOf("x", "y") → "x"
// ----------------------------------------------------------------------------

// ----------------------------------------------------------------------------
// TODO #3: Inside `Generics`, create a method named `Largest` that takes an
// array and returns its largest item.
//   - You'll compare items with CompareTo, which only compiles on an unknown
//     type T if you add the constraint for the interface that DECLARES
//     CompareTo (the Example project uses that interface on a generic).
//   - Tests call it as: Generics.Largest(new[] { 3, 9, 1 }) → 9
//                      Generics.Largest(words) → "zucchini"
//   - Body: loop through the array, track the largest so far, return it.
// ----------------------------------------------------------------------------

// ----------------------------------------------------------------------------
// TODO #4: Inside `Generics`, create a method named `Map` that works like
// JavaScript's array.map: it takes an array plus a "converter" and returns a
// new array with the converter applied to every item.
//   - The input and output element types are DIFFERENT, so this method needs
//     TWO type parameters.
//   - The converter parameter is a delegate type from the System namespace —
//     it represents "a function taking one type and returning another" (like
//     a typed JS callback). The Example project shows the spelling.
//   - Tests call it as: Generics.Map(numbers, n => $"#{n}") where numbers is
//     int[] and the result is string[] {"#1", "#2", "#3"}.
// ----------------------------------------------------------------------------

// ----------------------------------------------------------------------------
// TODO #5: Inside `Generics`, create a method named `Sum` that adds up every
// item in an array of numbers.
//   - T is an UNKNOWN numeric type here, so you need a constraint that
//     guarantees both a zero value and support for the += operator. The
//     System.Numerics namespace has an interface that provides exactly these
//     (INumber<T>) — see the Example project for usage.
//   - Tests call it as: Generics.Sum(new[] { 1, 2, 3 }) → 6
//                      Generics.Sum(doubles) → 4.0
// ----------------------------------------------------------------------------

// ----------------------------------------------------------------------------
// TODO #6: Create a public generic class named `Pair` that holds two values
// of the same type (no constraint needed):
//   - Read-only properties `First` and `Second`.
//   - A constructor taking both values and assigning them to the properties.
//   - An overridden `ToString()` returning the two values joined by "/" —
//     e.g. a pair of (1, 2) formats as "1/2".
//   - Tests use it as: new Pair<int>(1, 2), then read .First, .Second, and
//     call .ToString().
// ----------------------------------------------------------------------------

// ----------------------------------------------------------------------------
// TODO #7: Create a public STATIC generic class named `Factory` with one
// method:
//   - `Create()`, which returns a brand-new instance of the type parameter.
//   - `new T()` only compiles when T has the constraint guaranteeing a
//     parameterless constructor — that's the one you need here (it's a
//     well-known constraint shape; the Example project uses it).
//   - Tests use it as: Factory<StringBuilder>.Create(), then check the
//     result is a fresh, empty StringBuilder.
// ----------------------------------------------------------------------------
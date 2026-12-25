// ============================================================================
// Chapter 3, Course 1 Quiz — Generics and Type Parameters
// ============================================================================
// Your job: implement the generic members in `Generics.cs` so that the
// tests below pass. Run `dotnet test` after each change.
//
// Hints:
//   - The Example project's `Program.cs` shows every concept you need.
//   - Do NOT modify the test assertions — only fill in `Generics.cs`.
// ============================================================================

using System.Text;

namespace Quiz;

public class GenericsTests
{
    // ----------------------------------------------------------------------------
    // Test 1: A generic method works with any type
    // ----------------------------------------------------------------------------
    // FirstOf<T>(a, b) must return `a` (the first argument) regardless of T.
    [Fact]
    public void FirstOf_ReturnsFirstArgument()
    {
        Assert.Equal(1, Generics.FirstOf(1, 2));
        Assert.Equal("x", Generics.FirstOf("x", "y"));
    }

    // ----------------------------------------------------------------------------
    // Test 2: A constrained generic method
    // ----------------------------------------------------------------------------
    // Largest<T>(items) must return the largest item, using CompareTo.
    // The `where T : IComparable<T>` constraint is what makes CompareTo
    // callable — without it, this wouldn't compile.
    [Fact]
    public void Largest_FindsBiggestItem()
    {
        int[] numbers = { 3, 9, 1 };
        Assert.Equal(9, Generics.Largest(numbers));

        string[] words = { "pear", "apple", "zucchini" };
        Assert.Equal("zucchini", Generics.Largest(words));
    }

    // ----------------------------------------------------------------------------
    // Test 3: A generic class with constraints
    // ----------------------------------------------------------------------------
    // Pair<T> holds two values of the same type and must:
    //   - expose them as First and Second (read-only properties)
    //   - have a constructor Pair(T first, T second)
    //   - override ToString() to return "{First}/{Second}"
    [Fact]
    public void Pair_StoresAndFormatsTwoValues()
    {
        Pair<int> numbers = new Pair<int>(1, 2);
        Assert.Equal(1, numbers.First);
        Assert.Equal(2, numbers.Second);
        Assert.Equal("1/2", numbers.ToString());

        Pair<string> words = new Pair<string>("a", "b");
        Assert.Equal("a/b", words.ToString());
    }

    // ----------------------------------------------------------------------------
    // Test 4: Generic class with a `new()` constraint
    // ----------------------------------------------------------------------------
    // Factory<T>.Create() must return a NEW instance of T using
    // `new T()` — which requires the `where T : new()` constraint.
    [Fact]
    public void Factory_CreatesNewInstances()
    {
        StringBuilder created = Factory<StringBuilder>.Create();

        Assert.NotNull(created);
        Assert.Equal(0, created.Length);   // a fresh, empty instance
    }

    // ----------------------------------------------------------------------------
    // Test 5: Generic methods with two type parameters
    // ----------------------------------------------------------------------------
    // Map<TIn, TOut>(items, converter) must apply the conversion function to
    // every item — like JavaScript's array.map. (C# delegates are like JS
    // functions: Func<TIn, TOut> is "a function taking TIn, returning TOut".)
    [Fact]
    public void Map_ConvertsEveryItem()
    {
        int[] numbers = { 1, 2, 3 };
        string[] texts = Generics.Map(numbers, n => $"#{n}");

        Assert.Equal(new[] { "#1", "#2", "#3" }, texts);
    }

    // ----------------------------------------------------------------------------
    // Test 6: Constraints are enforced at compile time
    // ----------------------------------------------------------------------------
    // Sum<T>(items) must add up all items. The constraint
    // `where T : INumber<T>` (or a numeric constraint) guarantees + works.
    // This test proves the generic works for any numeric type.
    [Fact]
    public void Sum_AddsAllItems()
    {
        int[] ints = { 1, 2, 3 };
        Assert.Equal(6, Generics.Sum(ints));

        double[] doubles = { 1.5, 2.5 };
        Assert.Equal(4.0, Generics.Sum(doubles));
    }
}
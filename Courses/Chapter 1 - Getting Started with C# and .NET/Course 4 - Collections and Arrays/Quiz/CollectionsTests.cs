// ============================================================================
// Course 4 Quiz — Collections and Arrays
// ============================================================================
// Your job: implement the stubbed methods in `Collections.cs` so that the
// tests below pass. Run `dotnet test` after each change to check your work.
//
// Hints:
//   - The Example project's `Program.cs` shows every concept you need.
//   - Do NOT modify the test assertions — only fill in `Collections.cs`.
// ============================================================================

namespace Quiz;

public class CollectionsTests
{
    // ----------------------------------------------------------------------------
    // Test 1: Building a list
    // ----------------------------------------------------------------------------
    // BuildFruitList() must return a List<string> containing exactly
    // "apple", "banana", "cherry" in that order.
    [Fact]
    public void BuildFruitList_ReturnsExpectedList()
    {
        List<string> result = Collections.BuildFruitList();

        Assert.Equal(new[] { "apple", "banana", "cherry" }, result);
    }

    // ----------------------------------------------------------------------------
    // Test 2: Adding to a list
    // ----------------------------------------------------------------------------
    // AddEvenNumbers(max) must return a list of even numbers from 2 up to and
    // including `max` (AddEvenNumbers(6) → [2, 4, 6]). Use a loop and Add().
    [Fact]
    public void AddEvenNumbers_ReturnsEvensUpToMax()
    {
        Assert.Equal(new[] { 2, 4, 6 }, Collections.AddEvenNumbers(6));
        Assert.Equal(new[] { 2, 4 }, Collections.AddEvenNumbers(4));
        Assert.Empty(Collections.AddEvenNumbers(1));
    }

    // ----------------------------------------------------------------------------
    // Test 3: Removing from a list
    // ----------------------------------------------------------------------------
    // RemoveItem(list, item) must remove the FIRST occurrence of `item` from
    // `list` and return the modified list. Lists are reference types, so the
    // caller's list changes too — but return it anyway for convenience.
    [Fact]
    public void RemoveItem_RemovesFirstOccurrence()
    {
        List<string> items = new() { "a", "b", "c", "b" };
        List<string> result = Collections.RemoveItem(items, "b");

        Assert.Equal(new[] { "a", "c", "b" }, result);
    }

    // ----------------------------------------------------------------------------
    // Test 4: Dictionaries
    // ----------------------------------------------------------------------------
    // BuildAges() must return a Dictionary<string, int> with:
    //   "Alice" → 30, "Bob" → 25, "Charlie" → 35
    [Fact]
    public void BuildAges_ReturnsExpectedDictionary()
    {
        Dictionary<string, int> ages = Collections.BuildAges();

        Assert.Equal(3, ages.Count);
        Assert.Equal(30, ages["Alice"]);
        Assert.Equal(25, ages["Bob"]);
        Assert.Equal(35, ages["Charlie"]);
    }

    // ----------------------------------------------------------------------------
    // Test 5: Safe dictionary lookup
    // ----------------------------------------------------------------------------
    // GetAgeOrZero(ages, name) must return the age for `name`, or 0 if the
    // key is missing. Use TryGetValue (or ContainsKey) — do NOT let a
    // missing key throw an exception.
    [Fact]
    public void GetAgeOrZero_ReturnsZeroForMissingKey()
    {
        Dictionary<string, int> ages = new() { { "Alice", 30 } };

        Assert.Equal(30, Collections.GetAgeOrZero(ages, "Alice"));
        Assert.Equal(0, Collections.GetAgeOrZero(ages, "Nobody"));
    }

    // ----------------------------------------------------------------------------
    // Test 6: Counting with a list
    // ----------------------------------------------------------------------------
    // CountGreaterThan(list, threshold) must return how many values in the
    // list are strictly greater than `threshold`. Use foreach or a loop.
    [Fact]
    public void CountGreaterThan_CountsMatches()
    {
        List<int> numbers = new() { 1, 5, 3, 9, 7 };

        Assert.Equal(3, Collections.CountGreaterThan(numbers, 4)); // 5, 9, 7
        Assert.Equal(0, Collections.CountGreaterThan(numbers, 100));
        Assert.Equal(5, Collections.CountGreaterThan(numbers, 0));
    }
}
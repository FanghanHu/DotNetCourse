// ============================================================================
// YOUR TASK: fill in the missing code in each stub below.
// ============================================================================
// Each method body is just `throw new NotImplementedException();` — a
// placeholder. Replace it with real code so the method returns the value
// the tests expect. Read `CollectionsTests.cs` for the exact requirements.
//
// When you think you're done, run:
//
//     dotnet test
//
// All six tests must pass. Good luck!
// ============================================================================

namespace Quiz;

public static class Collections
{
    // TODO #1: Return a List<string> containing "apple", "banana", "cherry"
    // in that order. Hint: `new List<string>()` plus `.Add(...)`, or a
    // collection initializer `new() { ... }`.
    public static List<string> BuildFruitList()
    {
        throw new NotImplementedException();
    }

    // TODO #2: Return a list of even numbers from 2 up to and including
    // `max`. AddEvenNumbers(6) → [2, 4, 6]. Use a loop and `.Add()`.
    public static List<int> AddEvenNumbers(int max)
    {
        throw new NotImplementedException();
    }

    // TODO #3: Remove the FIRST occurrence of `item` from `list` and return
    // the list. Hint: `.Remove(item)` does exactly this.
    public static List<string> RemoveItem(List<string> list, string item)
    {
        throw new NotImplementedException();
    }

    // TODO #4: Return a Dictionary<string, int> with these entries:
    //   "Alice" → 30, "Bob" → 25, "Charlie" → 35.
    public static Dictionary<string, int> BuildAges()
    {
        throw new NotImplementedException();
    }

    // TODO #5: Return the age for `name` from `ages`, or 0 if the key is
    // missing. Do NOT throw on a missing key — use TryGetValue or
    // ContainsKey (see the Example project).
    public static int GetAgeOrZero(Dictionary<string, int> ages, string name)
    {
        throw new NotImplementedException();
    }

    // TODO #6: Return how many values in `numbers` are strictly greater
    // than `threshold`. Use a loop or foreach with a counter.
    public static int CountGreaterThan(List<int> numbers, int threshold)
    {
        throw new NotImplementedException();
    }
}
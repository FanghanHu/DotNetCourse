// ============================================================================
// Course 4 — Collections and Arrays
// ============================================================================
// JavaScript developers live in arrays: `const items = [1, 2, 3]` and grow
// them with `push`. C# has arrays too, but the workhorse collection is
// `List<T>` — dynamically sized and type-safe. Dictionaries (`Dictionary<K,V>`)
// are C#'s version of JavaScript's `Map`.
//
// Run with `dotnet run` and follow along.
// ============================================================================

using System;

// ----------------------------------------------------------------------------
// Concept #1: Arrays — fixed size, like a strict JS array
// ----------------------------------------------------------------------------
// An array has a FIXED length set at creation. You can't push to it.
int[] scores = new int[] { 90, 85, 77 };        // explicit
int[] zeros = new int[5];                        // five 0s, length 5

Console.WriteLine($"Array: [{string.Join(", ", scores)}], length={scores.Length}");
// Note: `.Length` (capital L, property) — JS uses `.length` (lowercase).
// Arrays are 0-indexed like JS: scores[0] is the first element.

scores[1] = 100;   // mutate by index — same as JS
Console.WriteLine($"After update: scores[1]={scores[1]}");

// You CAN create arrays with a shorter syntax:
int[] quick = { 1, 2, 3 };   // only in a declaration
Console.WriteLine($"Quick array: [{string.Join(", ", quick)}]");

// ----------------------------------------------------------------------------
// Concept #2: List<T> — the everyday collection (like a JS array)
// ----------------------------------------------------------------------------
// `List<T>` grows and shrinks dynamically. The `<T>` is a GENERIC type
// parameter: "a list of T" where T is whatever type you put in. We'll cover
// generics properly in Chapter 3; for now, read `List<int>` as "list of ints".
//
// JavaScript equivalent: a plain array with push/pop/splice.
List<string> fruits = new List<string>();        // empty list
fruits.Add("apple");                             // like arr.push("apple")
fruits.Add("banana");
fruits.Add("cherry");

fruits.Insert(1, "blueberry");                   // like arr.splice(1, 0, "blueberry")
fruits.RemoveAt(0);                              // remove "apple" (like arr.splice(0,1))

Console.WriteLine($"\nFruits: [{string.Join(", ", fruits)}]");
Console.WriteLine($"Count: {fruits.Count}");     // `.Count` — JS uses `.length`
Console.WriteLine($"Contains banana? {fruits.Contains("banana")}");  // like arr.includes()

// Indexing works just like JS:
Console.WriteLine($"First fruit: {fruits[0]}");

// `foreach` iterates anything with a sequence — arrays, lists, dictionaries:
Console.Write("foreach over list: ");
foreach (string fruit in fruits)
{
    Console.Write($"{fruit} ");
}
Console.WriteLine();

// ----------------------------------------------------------------------------
// Concept #3: Dictionary<K,V> — C#'s Map
// ----------------------------------------------------------------------------
// A dictionary stores key-value pairs with fast lookup by key.
// JavaScript equivalent: `new Map()` or a plain object.
Dictionary<string, int> ages = new Dictionary<string, int>();
ages["Alice"] = 30;          // set a key — like map.set("Alice", 30)
ages["Bob"] = 25;
ages["Charlie"] = 35;

Console.WriteLine($"\nAges: Alice={ages["Alice"]}, Bob={ages["Bob"]}");
Console.WriteLine($"Has Charlie? {ages.ContainsKey("Charlie")}");   // map.has()
Console.WriteLine($"Count: {ages.Count}");                           // map.size

// Iterate with foreach — each item is a KeyValuePair<TKey, TValue>:
foreach (KeyValuePair<string, int> entry in ages)
{
    Console.WriteLine($"  {entry.Key} is {entry.Value}");
}

// Safe lookup: TryGetValue avoids an exception if the key is missing
// (like checking `map.has(key)` before `map.get(key)` in JS).
if (ages.TryGetValue("Dana", out int danaAge))
{
    Console.WriteLine($"Dana is {danaAge}");
}
else
{
    Console.WriteLine("Dana not found — no crash, just a friendly message.");
}

// ----------------------------------------------------------------------------
// Concept #4: Quick tour of useful List<T> methods
// ----------------------------------------------------------------------------
List<int> numbers = new List<int> { 5, 3, 8, 1 };

numbers.Sort();                       // in place — like arr.sort() (but default is numeric!)
Console.WriteLine($"\nSorted: [{string.Join(", ", numbers)}]");

numbers.Reverse();                    // in place
Console.WriteLine($"Reversed: [{string.Join(", ", numbers)}]");

bool hasEight = numbers.Contains(8);  // like arr.includes(8)
Console.WriteLine($"Contains 8? {hasEight}");

numbers.Remove(8);                    // removes first match — like splice after indexOf
Console.WriteLine($"After remove(8): [{string.Join(", ", numbers)}]");

// ----------------------------------------------------------------------------
// Recap
// ----------------------------------------------------------------------------
//   - Arrays (`int[]`): fixed size, `.Length`
//   - `List<T>`: dynamic, `.Count`, Add/Remove/Insert/Contains — your JS array
//   - `Dictionary<K,V>`: key-value, `.Count`, TryGetValue — your JS Map
//   - `foreach` works on all of them
//
// That completes Chapter 1's courses! Next: the Final Project — a console
// Task Tracker that uses everything from this chapter.
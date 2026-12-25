// ============================================================================
// Chapter 3, Course 1 — Generics and Type Parameters
// ============================================================================
// If you've used TypeScript generics (`Array<T>`, `function identity<T>()`),
// the syntax will feel instantly familiar. C# generics differ in one big
// way: they are "reified" — the runtime KEEPS the type information, so
// `List<int>` and `List<string>` are genuinely different types at runtime
// (unlike Java's erasure, and closer to how TypeScript *feels*, though TS
// erases at compile time).
//
// Why generics? Without them you'd write the same code three times — for
// int, string, and Dog — or use `object` and cast everywhere (error-prone).
//
// Demo code first (top-level statements rule), types below.
// Run with `dotnet run`.
// ============================================================================

// ----------------------------------------------------------------------------
// Concept #1: Generic methods
// ----------------------------------------------------------------------------
// One method, every type. The compiler generates type-specific code as
// needed — no casting, no boxing, no runtime surprises.
int a = 1, b = 2;
Swap(ref a, ref b);
Console.WriteLine($"After Swap: a={a}, b={b}");

string s1 = "hello", s2 = "world";
Swap(ref s1, ref s2);
Console.WriteLine($"After Swap: s1={s1}, s2={s2}");

// ----------------------------------------------------------------------------
// Concept #2: Generic classes — you've been using them all along
// ----------------------------------------------------------------------------
// `List<T>`, `Dictionary<TKey, TValue>`, `KeyValuePair<TKey, TValue>` —
// every collection in Chapter 1 was generic. Now you can write your own.
//
// TypeScript comparison:
//   class Stack<T> { private items: T[] = []; push(item: T) {...} }
// Same idea — but C# checks it at compile time AND keeps T at runtime.
Stack<int> numberStack = new Stack<int>();
numberStack.Push(1);
numberStack.Push(2);
Console.WriteLine($"Popped: {numberStack.Pop()}, count: {numberStack.Count}");

Stack<string> wordStack = new Stack<string>();
wordStack.Push("panicked");
Console.WriteLine($"Popped: {wordStack.Pop()}");

// ----------------------------------------------------------------------------
// Concept #3: Type constraints — `where` clauses
// ----------------------------------------------------------------------------
// By default, T can be ANY type. Often you need T to support an operation
// (compare, print, default-construct). Constraints say: "T must be at
// least this capable."
//
// TypeScript: `function max<T extends number>(a: T, b: T): T`
// C#:         `TMax Max<T>(T a, T b) where T : IComparable<T>`
Console.WriteLine($"Max of 3 and 7: {Max(3, 7)}");
Console.WriteLine($"Max of 'apple' and 'banana': {Max("apple", "banana")}");

// ----------------------------------------------------------------------------
// Concept #4: Multiple constraints and `new()`
// ----------------------------------------------------------------------------
// `where T : IComparable<T>, new()` — "T must implement IComparable<T>
// AND have a parameterless constructor." Constraints combine with commas.
// The `CreateInstance<T>()` method below uses both: it can `new T()`
// safely because the constraint guarantees a parameterless constructor.
Point origin = CreateInstance<Point>();
Console.WriteLine($"\nCreated via constraint: {origin}");
// ----------------------------------------------------------------------------
// Recap
// ----------------------------------------------------------------------------
//   - <T> → type parameter (same syntax as TypeScript)
//   - reified: runtime keeps type info (List<int> ≠ List<string> at runtime)
//   - where T : ... → constraints; combine with commas; new() for ctors
//
// Next up: Course 2 — LINQ.
// ============================================================================
// Type and method definitions (after top-level statements)
// ============================================================================

// ----------------------------------------------------------------------------
// Concept #1 (definition): A generic method
// ----------------------------------------------------------------------------
// `ref` lets the method modify the caller's variables — like passing a
// box and swapping its contents. JavaScript has no equivalent (primitives
// are passed by value); objects "just work" because they're references.
void Swap<T>(ref T first, ref T second)
{
    T temp = first;
    first = second;
    second = temp;
}

// ----------------------------------------------------------------------------
// Concept #3 (definition): A constrained generic method
// ----------------------------------------------------------------------------
// `where T : IComparable<T>` guarantees T supports CompareTo — so we can
// call it. Without the constraint, the compiler would refuse `a.CompareTo(b)`
// because "any type" doesn't promise that method.
T Max<T>(T a, T b) where T : IComparable<T>
{
    return a.CompareTo(b) > 0 ? a : b;
}

// A generic method with TWO constraints: an interface AND new().
T CreateInstance<T>() where T : new()
{
    return new T();   // safe: the constraint promises a parameterless ctor
}

// A simple type to demonstrate CreateInstance:
public struct Point
{
    public int X { get; set; }
    public int Y { get; set; }

    public override string ToString() => $"({X}, {Y})";
}

// ----------------------------------------------------------------------------
// Concept #2 (definition): A generic class
// ----------------------------------------------------------------------------
public class Stack<T>
{
    private List<T> items = new List<T>();

    public int Count => items.Count;   // expression-bodied read-only property

    public void Push(T item)
    {
        items.Add(item);
    }

    public T Pop()
    {
        if (items.Count == 0)
        {
            // throw is covered in Chapter 3, Course 4 — for now, know it
            // means "stop and report an error".
            throw new InvalidOperationException("Stack is empty.");
        }

        T last = items[items.Count - 1];
        items.RemoveAt(items.Count - 1);
        return last;
    }
}
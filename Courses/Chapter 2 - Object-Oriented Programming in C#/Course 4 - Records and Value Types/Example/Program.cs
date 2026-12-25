// ============================================================================
// Chapter 2, Course 4 — Records and Value Types
// ============================================================================
// C# has TWO kinds of types:
//   - REFERENCE types (`class`): the variable holds a reference to heap data
//   - VALUE types (`struct`, and all numeric types): the variable holds the
//     data itself; assignment COPIES it
//
// `record` (C# 9+) is a reference type with a superpower: it compares by
// VALUE (like a deep-equal in JavaScript's assert libraries) and is
// immutable by default. If you've used TypeScript, think of a record as
// "an object literal type with structural equality, built into the language."
//
// Demo code first (top-level statements rule), types below.
// Run with `dotnet run`.
// ============================================================================

// ----------------------------------------------------------------------------
// Concept #1: Records — value-based equality
// ----------------------------------------------------------------------------
// Two separately created points with the same coordinates are EQUAL.
// With a `class`, they would not be (reference equality) — try swapping
// PointRecord for PointClass below to see the difference.
PointRecord a = new PointRecord(1, 2);
PointRecord b = new PointRecord(1, 2);

Console.WriteLine($"Records equal? {a == b}");        // True — compares values
Console.WriteLine($"Records Equals? {a.Equals(b)}");  // True

PointClass x = new PointClass(1, 2);
PointClass y = new PointClass(1, 2);
Console.WriteLine($"Classes equal? {x == y}");        // False — compares references
Console.WriteLine($"Classes same object? {ReferenceEquals(x, y)}");

// ----------------------------------------------------------------------------
// Concept #2: Records are immutable by default
// ----------------------------------------------------------------------------
// `init`-only properties: settable at creation, frozen afterwards.
// (Like JavaScript's Object.freeze, but per-property and compile-checked.)
PointRecord p = new PointRecord(1, 2);
// p.X = 99;   // ❌ Error: init-only property — cannot be assigned after creation

// The "with" expression creates a COPY with one change — like spread syntax:
//   const larger = { ...point, x: 99 }
PointRecord larger = p with { X = 99 };
Console.WriteLine($"\nOriginal: {p}, Modified copy: {larger}");
// The original is untouched — records give you safe "functional updates".

// ----------------------------------------------------------------------------
// Concept #3: Value types (struct) — copied on assignment
// ----------------------------------------------------------------------------
// A Money struct holds decimal amount + currency. Assigning it to another
// variable copies the DATA (Chapter 1 recap: value types copy, reference
// types share).
Money price = new Money(19.99m, "USD");
Money samePrice = price;          // copies the struct
samePrice.Amount = 29.99m;        // change the copy...
Console.WriteLine($"\nprice.Amount = {price.Amount} (unchanged — it's a copy)");
Console.WriteLine($"samePrice.Amount = {samePrice.Amount}");

// ----------------------------------------------------------------------------
// Concept #4: When to use what
// ----------------------------------------------------------------------------
//   - record → data carriers: DTOs, config, results, anything compared
//              or copied a lot (immutable by default = fewer bugs)
//   - class  → objects with behavior and identity (BankAccount, Dog)
//   - struct → small, short-lived value-like data (Point, Money, Color)
//
// JavaScript has only one kind (objects) — C# lets you choose the right
// semantics for the job.
// ============================================================================
// Type definitions (after top-level statements)
// ============================================================================

// ----------------------------------------------------------------------------
// Concept #5: Defining a record
// ----------------------------------------------------------------------------
// The concise form: `record PointRecord(int X, int Y)` — the compiler
// generates a constructor, properties, Equals, GetHashCode, and ToString
// automatically. That's a LOT of boilerplate for free.
//
// JavaScript comparison: an immutable value object with deep equality:
//   const point = Object.freeze({ x: 1, y: 2 });
//   deepEqual(point1, point2)  // records do this with ==
public record PointRecord(int X, int Y);

// The expanded form — same thing, but you can see the pieces:
public record PersonRecord
{
    public string Name { get; init; } = "";   // `init` = set at creation only
    public int Age { get; init; }

    // Custom ToString — records generate one, but you can improve it:
    public override string ToString() => $"{Name}, {Age}";
}

// ----------------------------------------------------------------------------
// Concept #6: A plain class for comparison
// ----------------------------------------------------------------------------
// Same shape as PointRecord, but reference semantics: == compares
// references, not contents.
public class PointClass
{
    public int X { get; set; }
    public int Y { get; set; }

    public PointClass(int x, int y)
    {
        X = x;
        Y = y;
    }
}

// ----------------------------------------------------------------------------
// Concept #7: Defining a struct (value type)
// ----------------------------------------------------------------------------
// `struct` instead of `class` → the variable holds the data directly.
// structs should be SMALL and mutable-with-care; the compiler even warns
// when you mutate a field of a readonly struct member.
public struct Money
{
    public decimal Amount { get; set; }
    public string Currency { get; set; }

    public Money(decimal amount, string currency)
    {
        Amount = amount;
        Currency = currency;
    }

    public override string ToString() => $"{Amount:F2} {Currency}";
}
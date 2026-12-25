// ============================================================================
// Course 2 — Variables and Data Types
// ============================================================================
// In JavaScript, variables are "dynamically typed": a variable can hold a
// number now and a string later, and the language never complains.
//
// C# is "statically typed": every variable has a fixed type decided at
// COMPILE time. This gives you editor autocompletion, compile-time error
// checking, and faster runtime performance — but it means you must say what
// kind of data a variable holds.
//
// Run this program with `dotnet run` and read the output alongside the
// comments below.
// ============================================================================

// ----------------------------------------------------------------------------
// Concept #1: The basic types — int, double, bool, string
// ----------------------------------------------------------------------------
// JavaScript has ONE number type (`number`, a 64-bit float) and one boolean
// type. C# splits numbers into several types. The two you will use most:
//
//   - `int`    : whole numbers (32-bit integer)     → like a strict `number`
//   - `double` : decimal numbers (64-bit float)     → like JS `number`
//   - `bool`   : true/false                          → like JS `boolean`
//   - `string` : text                                → like JS `string`
//
// Explicit type declaration: `type name = value;`
// Compare to JS: `let name = value;` — C# just adds the type in front.
int age = 30;
double temperature = 98.6;
bool isRaining = false;
string city = "Seattle";

Console.WriteLine($"Age: {age}, Temperature: {temperature}°F, Raining: {isRaining}, City: {city}");

// ----------------------------------------------------------------------------
// Concept #2: `var` — type inference, NOT dynamic typing
// ----------------------------------------------------------------------------
// `var` tells the compiler "infer the type from the value on the right."
// It looks like JavaScript's `let`, but there's a crucial difference:
// once inferred, the type is FIXED. This is NOT the same as dynamic typing.
int score = 42;          // explicit: `score` is an int
var level = "Expert";    // inferred: `level` is a string (from the value)
var price = 19.99;       // inferred: `price` is a double (from the value)

// If you try to reassign a different type, the compiler errors out:
//   level = 42;   // ❌ Error: cannot convert int to string
// In JavaScript, that would be perfectly fine. In C#, it won't compile.

Console.WriteLine($"Score: {score}, Level: {level}, Price: ${price:F2}");

// ----------------------------------------------------------------------------
// Concept #3: Integer division vs floating-point division
// ----------------------------------------------------------------------------
// This surprises most beginners coming from JavaScript.
//
// In JavaScript:  7 / 2  →  3.5   (all numbers are floats)
// In C#:         7 / 2   →  3     (int / int = int, the remainder is DROPPED)
//
// To get a decimal result, at least one operand must be a `double`.
int wholeDivide = 7 / 2;            // 3  (integer division, truncates)
int remainder = 7 % 2;              // 1  (modulo: the leftover, like JS %)
double floatDivide = 7.0 / 2;       // 3.5 (at least one side is a double)
double alsoFloat = 7 / 2.0;         // 3.5 (same idea, other side)

Console.WriteLine($"7 / 2 = {wholeDivide} (int)");
Console.WriteLine($"7 % 2 = {remainder}");
Console.WriteLine($"7.0 / 2 = {floatDivide} (double)");
Console.WriteLine($"7 / 2.0 = {alsoFloat} (double, other side)");

// ----------------------------------------------------------------------------
// Concept #4: String interpolation — building text from variables
// ----------------------------------------------------------------------------
// The `$"..."` syntax embeds expressions inside `{ }`. It's C#'s version of
// JavaScript template literals: `` `Hi ${name}` `` becomes `$"Hi {name}"`.
string name = "Alice";
int greetingNumber = 1;

string message = $"Hello, {name}! You are message #{greetingNumber}.";
// You can even put math or method calls inside the braces:
string mathMessage = $"2 + 2 = {2 + 2}, and 'abc'.Length = {"abc".Length}.";

Console.WriteLine(message);
Console.WriteLine(mathMessage);

// ----------------------------------------------------------------------------
// Concept #5: Value types vs reference types (the big one)
// ----------------------------------------------------------------------------
// This is the concept with NO direct JavaScript equivalent, so take it slow.
//
// VALUE TYPES (int, double, bool, struct, etc.):
//   The variable holds the actual data. When you assign it to another
//   variable, the DATA IS COPIED. Changing one does not affect the other.
//
// REFERENCE TYPES (string, class, arrays, etc.):
//   The variable holds a REFERENCE (like a pointer) to data stored elsewhere.
//   When you assign it, the REFERENCE is copied — both variables now point
//   at the same object. This is what JavaScript objects do too.
//
// Let's see both behaviors:

// --- Value type: a copy is made ---
int original = 10;
int copy = original;   // the VALUE 10 is copied into `copy`
copy = 99;             // change `copy`...
Console.WriteLine($"\nValue type: original={original}, copy={copy}");
// Output: original=10, copy=99  → they are INDEPENDENT

// --- Reference type: the reference is shared ---
// Note: `string` is special — it *acts* like a value type in assignment
// because strings are immutable. To really see reference behavior we use
// an array (a reference type that can be modified in place).
int[] numbers = new int[] { 1, 2, 3 };       // `numbers` holds a reference
int[] sameNumbers = numbers;                 // the REFERENCE is copied
sameNumbers[0] = 99;                         // modify through the copy...
Console.WriteLine($"Reference type: numbers[0]={numbers[0]}, sameNumbers[0]={sameNumbers[0]}");
// Output: numbers[0]=99, sameNumbers[0]=99  → they point at the SAME array

// ----------------------------------------------------------------------------
// Concept #6: `null` — "no value" (but not `undefined`)
// ----------------------------------------------------------------------------
// JavaScript has both `null` and `undefined`. C# has only `null`, meaning
// "this reference points at nothing." Value types (int, double, bool) can't
// be null unless you explicitly ask for a nullable version (`int?`).
string? maybeName = null;                   // `?` makes a string nullable
int? maybeAge = null;                       // nullable int
string realName = maybeName ?? "Anonymous"; // `??` = "use this if null"
                                            // (like JS `??` or `||`)

Console.WriteLine($"\nNull handling: maybeName={(maybeName ?? "(null)")}, maybeAge={(maybeAge?.ToString() ?? "(null)")}, name={realName}");

// ----------------------------------------------------------------------------
// That's the type system in a nutshell!
// ----------------------------------------------------------------------------
// Remember the three big ideas:
//   1. Types are fixed at compile time — `var` infers, it doesn't loosen.
//   2. `int / int` truncates — use `double` when you need a fraction.
//   3. Value types copy data; reference types share it.
//
// Next up: Course 3 — Control Flow (conditionals and loops).
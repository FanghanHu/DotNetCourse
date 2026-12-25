// ============================================================================
// Course 3 — Control Flow: Loops and Conditionals
// ============================================================================
// Good news first: conditionals and loops in C# look almost identical to
// JavaScript. `if`/`else`, `for`, `while`, and even the ternary `? :`
// operator work the same way.
//
// The new ideas in this course:
//   1. `switch` EXPRESSIONS (C# 8+) — a `switch` that returns a value
//   2. Pattern matching — matching on shape/type/value, not just equality
//
// Run with `dotnet run` and follow along.
// ============================================================================

// ----------------------------------------------------------------------------
// Concept #1: if / else if / else — identical to JavaScript
// ----------------------------------------------------------------------------
int score = 85;

if (score >= 90)
{
    Console.WriteLine("Grade: A");
}
else if (score >= 80)
{
    Console.WriteLine("Grade: B");   // ← this one runs
}
else
{
    Console.WriteLine("Grade: C or worse");
}

// One difference to note: C# requires braces `{ }` for multi-line blocks,
// and by convention puts the opening brace on its own line (Allman style),
// though same-line style also works. JavaScript allows braceless
// single-line statements; C# allows that too but it's discouraged.

// ----------------------------------------------------------------------------
// Concept #2: The ternary operator — same as JavaScript
// ----------------------------------------------------------------------------
// JavaScript:  const status = age >= 18 ? "adult" : "minor";
// C#:          same syntax!
int age = 20;
string status = age >= 18 ? "adult" : "minor";
Console.WriteLine($"Status: {status}");

// ----------------------------------------------------------------------------
// Concept #3: switch STATEMENT — like JavaScript, but NO fall-through
// ----------------------------------------------------------------------------
// In JavaScript, a `case` without `break` "falls through" to the next case.
// In C#, fall-through is a compile ERROR unless you explicitly write `goto`.
// Every case must end with `break`, `return`, or similar — which actually
// removes a whole class of JavaScript bugs.
string dayType = "Saturday";

switch (dayType)
{
    case "Monday":
    case "Tuesday":
    case "Wednesday":
    case "Thursday":
    case "Friday":
        Console.WriteLine("Weekday — time to code!");
        break;   // required: stop here
    case "Saturday":
    case "Sunday":
        Console.WriteLine("Weekend — rest up!");
        break;
    default:
        Console.WriteLine("Not a valid day.");
        break;
}

// ----------------------------------------------------------------------------
// Concept #4: switch EXPRESSIONS (C# 8+) — no direct JavaScript equivalent
// ----------------------------------------------------------------------------
// A switch expression RETURNS a value, so you can write decisions as an
// assignment. No `break` needed — each arm produces a value with `=>`.
// Think of it as a super-charged ternary or an object-map lookup.
int hour = 14;

string timeOfDay = hour switch
{
    < 12 => "morning",
    < 18 => "afternoon",
    _ => "evening"          // `_` is the discard pattern: "anything else"
                           // (like JavaScript's `default:`)
};

Console.WriteLine($"It is {timeOfDay}.");

// ----------------------------------------------------------------------------
// Concept #5: Loops — for, foreach, while (all familiar from JavaScript)
// ----------------------------------------------------------------------------

// `for` loop — identical to JavaScript's `for`
Console.Write("for loop: ");
for (int i = 0; i < 5; i++)
{
    Console.Write($"{i} ");
}
Console.WriteLine();

// `foreach` loop — C#'s version of JavaScript's `for...of`
string[] fruits = { "apple", "banana", "cherry" };
Console.Write("foreach loop: ");
foreach (string fruit in fruits)
{
    Console.Write($"{fruit} ");
}
Console.WriteLine();

// `while` loop — identical to JavaScript's `while`
int countdown = 3;
Console.Write("while loop: ");
while (countdown > 0)
{
    Console.Write($"{countdown} ");
    countdown--;   // C# has -- and ++ like JavaScript
}
Console.WriteLine("go!");

// ----------------------------------------------------------------------------
// Concept #6: Pattern matching with `is` (C# 7+)
// ----------------------------------------------------------------------------
// The `is` keyword tests whether a value matches a PATTERN — not just
// equality, but ranges, types, and more. JavaScript has nothing quite like
// this; the closest is `instanceof` plus some manual range checks.
object mystery = 42;

if (mystery is int)
{
    Console.WriteLine($"mystery is an int with value {mystery}");
}

// `is not` for the negative (C# 9+):
if (mystery is not string)
{
    Console.WriteLine("mystery is definitely NOT a string");
}

// ----------------------------------------------------------------------------
// Concept #7: Pattern matching inside switch expressions (the powerful one)
// ----------------------------------------------------------------------------
// Combine switch expressions with patterns: match on ranges, types, and
// constants in one place. This replaces long if/else-if chains.
DescribeValue(5);
DescribeValue(-3);
DescribeValue("hello");
DescribeValue(3.14);

static void DescribeValue(object value)
{
    string description = value switch
    {
        int i when i > 0 => $"positive int {i}",     // `when` = extra condition
        int i when i < 0 => $"negative int {i}",
        int => "zero (an int)",                       // no `when`: matches 0
        string s => $"string of length {s.Length}",
        double d => $"double {d}",
        _ => "something else"
    };

    Console.WriteLine(description);
}

// ----------------------------------------------------------------------------
// Recap
// ----------------------------------------------------------------------------
//   - if/else, ternary, for, foreach, while: same as JavaScript
//   - switch: no fall-through (safer than JS)
//   - switch expressions + patterns: C#'s superpower for routing values
//
// Next up: Course 4 — Collections and Arrays.
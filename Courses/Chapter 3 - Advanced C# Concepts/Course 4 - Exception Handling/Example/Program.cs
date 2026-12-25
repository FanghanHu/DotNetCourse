// ============================================================================
// Chapter 3, Course 4 — Exception Handling
// ============================================================================
// JavaScript and C# share the try/catch/finally shape, but C# adds three
// things JS doesn't have:
//
//   1. TYPED exceptions — catch specific types (like catching specific
//      error classes in JS, but enforced)
//   2. Exception FILTERS — `catch (Exception ex) when (ex.StatusCode == 404)`
//      — a conditional catch, no JS equivalent
//   3. Custom exception TYPES — derive from Exception and carry data
//      (like `class HttpError extends Error` with extra fields)
//
// Golden rules (same in both languages):
//   - Don't swallow exceptions with an empty catch
//   - Don't use exceptions for normal control flow
//   - Catch the narrowest type you can actually handle
//
// Run with `dotnet run`.
// ============================================================================

// ----------------------------------------------------------------------------
// Concept #1: try / catch — the basics
// ----------------------------------------------------------------------------
// JavaScript:
//   try { JSON.parse("{invalid") } catch (e) { console.log(e.message) }
//
// C# is the same shape, but `ex` has a TYPE:
try
{
    int parsed = int.Parse("not a number");   // throws FormatException
    Console.WriteLine(parsed);
}
catch (FormatException ex)
{
    // Specific catch: only FormatException lands here.
    Console.WriteLine($"FormatException: {ex.Message}");
}
catch (Exception ex)
{
    // General catch: everything else. Order matters — specific first!
    Console.WriteLine($"Some other error: {ex.Message}");
}

// ----------------------------------------------------------------------------
// Concept #2: finally — always runs
// ----------------------------------------------------------------------------
// Like JS: runs whether an exception was thrown or not — even if the catch
// re-throws. Perfect for cleanup (close files, release locks).
Console.WriteLine("\n--- finally demo ---");
try
{
    Console.WriteLine("Working...");
    throw new InvalidOperationException("Something broke");
}
catch (InvalidOperationException)
{
    Console.WriteLine("Caught it.");
}
finally
{
    // This runs NO MATTER WHAT:
    Console.WriteLine("finally: cleaning up (runs always)");
}

// ----------------------------------------------------------------------------
// Concept #3: Custom exception types
// ----------------------------------------------------------------------------
// JavaScript:
//   class ValidationError extends Error {
//     constructor(field, message) { super(message); this.field = field; }
//   }
//
// C#: derive from Exception. Your exception can carry typed data — see
// ValidationException below (defined at the bottom of this file).
try
{
    ValidateAge(-5);
}
catch (ValidationException ex)
{
    // The custom type carries structured data — no string parsing:
    Console.WriteLine($"\nValidation failed on '{ex.Field}': {ex.Message}");
}

// ----------------------------------------------------------------------------
// Concept #4: Exception filters (`when`) — C#'s superpower
// ----------------------------------------------------------------------------
// A catch clause can have a CONDITION. If the condition is false, the
// exception is NOT handled by this catch — it keeps looking down the list.
// JavaScript has nothing like this (you'd write if-checks inside catch).
try
{
    ThrowByStatusCode(404);
}
catch (HttpRequestException ex) when (ex.StatusCode == 404)
{
    // Only catches 404s:
    Console.WriteLine($"Filter caught: {ex.StatusCode} Not Found");
}
catch (HttpRequestException ex)
{
    // Everything else from this type:
    Console.WriteLine($"General catch: {ex.StatusCode}");
}

// ----------------------------------------------------------------------------
// Concept #5: throw ex / throw ex — re-throwing
// ----------------------------------------------------------------------------
// Inside a catch, `throw;` (no argument) re-throws the SAME exception,
// preserving its stack trace. `throw ex;` RESETS the stack trace — a
// classic debugging trap. Prefer bare `throw`.
try
{
    try
    {
        throw new IOException("disk on fire");
    }
    catch (IOException)
    {
        Console.WriteLine("\nLogging the error...");
        throw;   // re-throw, stack trace intact
    }
}
catch (IOException ex)
{
    Console.WriteLine($"Outer catch sees: {ex.Message}");
}

// ----------------------------------------------------------------------------
// Concept #6: Exception hierarchy — catch the base, catch them all
// ----------------------------------------------------------------------------
// All exceptions derive from System.Exception. Catching `Exception` is the
// last resort (like catching `Error` in JS) — fine at app boundaries
// (top level, web request handlers), bad in the middle of your code.
try
{
    await MightFailAsync();
}
catch (Exception ex)
{
    // Top-level safety net: log and keep the app alive.
    Console.WriteLine($"Top-level handler: {ex.GetType().Name}");
}

// ----------------------------------------------------------------------------
// Recap
// ----------------------------------------------------------------------------
//   - try/catch/finally — same as JS, but catches are TYPED
//   - specific catches FIRST, general LAST
//   - custom exceptions: derive from Exception, carry typed data
//   - `when` filters: conditional catches
//   - bare `throw;` to re-throw (never `throw ex;`)
//
// Next: the Final Project — a Data Processor.
// ============================================================================
// Type and method definitions (after top-level statements)
// ============================================================================

// ----------------------------------------------------------------------------
// Local helper functions (must come before type declarations — see the
// top-level statements rule from Chapter 2, Course 1).
// ----------------------------------------------------------------------------

void ValidateAge(int age)
{
    if (age < 0)
    {
        // Throwing a CUSTOM exception with structured context:
        throw new ValidationException("age", "Age cannot be negative");
    }
}

void ThrowByStatusCode(int statusCode)
{
    throw new HttpRequestException(statusCode);
}

async Task MightFailAsync()
{
    await Task.Delay(10);
    throw new TimeoutException("Simulated timeout");
}

// ----------------------------------------------------------------------------
// Concept #3 (definition): A custom exception
// ----------------------------------------------------------------------------
// Derive from Exception. The (string message) constructor call chains to
// the base — like `super(message)` in JS.
public class ValidationException : Exception
{
    // Typed data carried by the exception:
    public string Field { get; }

    public ValidationException(string field, string message)
        : base(message)
    {
        Field = field;
    }
}

// A stand-in for a real HTTP client exception (we're offline, so we
// simulate one with a minimal type):
public class HttpRequestException : Exception
{
    public int StatusCode { get; }

    public HttpRequestException(int statusCode)
        : base($"HTTP {statusCode}")
    {
        StatusCode = statusCode;
    }
}
// ============================================================================
// Chapter 4, Course 4 — Services/GreetingService.cs and RequestCounter.cs
// ============================================================================
// Two services demonstrating the DI lifetimes:
//   - GreetingService: SINGLETON (one instance for the whole app)
//   - RequestCounter:  SCOPED (one instance per request)
// ============================================================================

namespace Example.Services;

// ----------------------------------------------------------------------------
// A singleton service — safe because it holds no per-request state.
// ----------------------------------------------------------------------------
public class GreetingService
{
    private readonly int instanceId = Environment.CurrentManagedThreadId;

    public string Greet(string name)
    {
        return $"Hello, {name}! (service instance #{instanceId})";
    }
}

// ----------------------------------------------------------------------------
// A scoped service — one instance per request. Created fresh for each
// incoming request, shared by everything in that request, then disposed.
// (EF Core's DbContext works exactly this way.)
// ----------------------------------------------------------------------------
public class RequestCounter
{
    private int count;

    public int Increment() => ++count;
    public int Current => count;
}
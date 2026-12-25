// ============================================================================
// YOUR TASK: implement the async methods below.
// ============================================================================
// Read `AsyncTasksTests.cs` for the exact expected behavior. Each method
// is marked `async` and returns a Task — your job is the body.
//
// When you think you're done, run:
//
//     dotnet test
//
// All six tests must pass. Good luck!
// ============================================================================

namespace Quiz;

public static class AsyncTasks
{
    // TODO #1: Wait for `delayMs` (use Task.Delay), then return
    // "value after {delayMs}ms".
    public static async Task<string> FetchValueAsync(int delayMs)
    {
        throw new NotImplementedException();
    }

    // TODO #2: For each delay in `delays`, start a task that waits that
    // long and returns "done:{delay}". Start them ALL first (so they run
    // in parallel), then await them together with Task.WhenAll and return
    // the results in the original order.
    // Hint: you may need a small private helper method to produce each
    // "done:{delay}" task — an async local function or private static
    // method both work.
    public static async Task<string[]> RunAllAsync(int[] delays)
    {
        throw new NotImplementedException();
    }

    // TODO #3: Wait a short moment (Task.Delay), then throw
    // InvalidOperationException("boom").
    public static async Task FailAsync()
    {
        throw new NotImplementedException();
    }

    // TODO #4: Await FetchValueAsync(10) (to prove async methods can call
    // each other), then return `input` in upper case with "!" appended.
    public static async Task<string> ProcessAsync(string input)
    {
        throw new NotImplementedException();
    }

    // TODO #5: Start one task per delay (each returning its index), await
    // Task.WhenAny, and return the index of the task that completed first.
    // Hint: again, a small helper that delays then returns its index keeps
    // this clean.
    public static async Task<int> FastestAsync(int[] delays)
    {
        throw new NotImplementedException();
    }

    // TODO #6: Await Task.Delay(ms, token). If `token` is cancelled before
    // the delay finishes, Task.Delay throws OperationCanceledException on
    // its own — you just need to pass the token through.
    public static async Task CancelAfterAsync(int ms, CancellationToken token)
    {
        throw new NotImplementedException();
    }
}
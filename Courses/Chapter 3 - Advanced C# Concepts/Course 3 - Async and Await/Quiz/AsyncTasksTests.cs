// ============================================================================
// Chapter 3, Course 3 Quiz — Async and Await
// ============================================================================
// Your job: implement the async methods in `AsyncTasks.cs` so that the
// tests below pass. Run `dotnet test` after each change.
//
// Hints:
//   - The Example project's `Program.cs` shows every concept you need.
//   - Do NOT modify the test assertions — only fill in `AsyncTasks.cs`.
//   - Tests use `async Task` themselves and `await` your methods —
//     xUnit supports this natively.
// ============================================================================

namespace Quiz;

public class AsyncTasksTests
{
    // ----------------------------------------------------------------------------
    // Test 1: A simple async method returning a value
    // ----------------------------------------------------------------------------
    // FetchValueAsync(delayMs) must wait (simulated) and then return the
    // string "value after {delayMs}ms".
    [Fact]
    public async Task FetchValueAsync_ReturnsAfterDelay()
    {
        string result = await AsyncTasks.FetchValueAsync(10);

        Assert.Equal("value after 10ms", result);
    }

    // ----------------------------------------------------------------------------
    // Test 2: Task.WhenAll — parallel work
    // ----------------------------------------------------------------------------
    // RunAllAsync(delays) must start all tasks and return their results IN
    // ORDER. The total elapsed time must be close to the MAX delay, not the
    // sum — proving they ran in parallel.
    [Fact]
    public async Task RunAllAsync_RunsInParallel()
    {
        int[] delays = { 100, 20, 40 };

        DateTime start = DateTime.UtcNow;
        string[] results = await AsyncTasks.RunAllAsync(delays);
        int elapsed = (int)(DateTime.UtcNow - start).TotalMilliseconds;

        Assert.Equal(new[] { "done:100", "done:20", "done:40" }, results);
        Assert.True(elapsed < 250, $"Expected parallel execution, but took {elapsed}ms (sum would be 160ms+)");
    }

    // ----------------------------------------------------------------------------
    // Test 3: Exceptions surface at the await
    // ----------------------------------------------------------------------------
    // FailAsync() must throw InvalidOperationException("boom") after a
    // short delay. The test proves the exception is catchable at the await.
    [Fact]
    public async Task FailAsync_ThrowsAtAwait()
    {
        // Assert.ThrowsAsync catches exceptions from async methods:
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => AsyncTasks.FailAsync());
    }

    // ----------------------------------------------------------------------------
    // Test 4: Async chaining
    // ----------------------------------------------------------------------------
    // ProcessAsync(input) must: wait a little, then return the input in
    // upper case with "!" appended (e.g. "hi" → "HI!"). It must await
    // FetchValueAsync internally (proving async methods can call each other).
    [Fact]
    public async Task ProcessAsync_ChainsAsyncWork()
    {
        string result = await AsyncTasks.ProcessAsync("hi");

        Assert.Equal("HI!", result);
    }

    // ----------------------------------------------------------------------------
    // Test 5: Task.WhenAny — first completed wins
    // ----------------------------------------------------------------------------
    // FastestAsync(delays) must return the index of the fastest task.
    // ( delays = { 100, 10, 50 } → 1 )
    [Fact]
    public async Task FastestAsync_FindsFirstCompleted()
    {
        int index = await AsyncTasks.FastestAsync(new int[] { 100, 10, 50 });

        Assert.Equal(1, index);
    }

    // ----------------------------------------------------------------------------
    // Test 6: Cancellation support
    // ----------------------------------------------------------------------------
    // CancelAfterAsync(ms, token) must complete normally if the token is
    // NOT cancelled, but throw OperationCanceledException when the token
    // IS cancelled before the delay finishes.
    [Fact]
    public async Task CancelAfterAsync_RespectsCancellation()
    {
        // Not cancelled → completes:
        await AsyncTasks.CancelAfterAsync(10, CancellationToken.None);

        // Cancelled → throws:
        using CancellationTokenSource cts = new();
        cts.CancelAfter(10);   // cancels after 10ms...
        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => AsyncTasks.CancelAfterAsync(500, cts.Token));
    }
}
// ============================================================================
// Chapter 3, Course 3 — Async and Await
// ============================================================================
// If you've written JavaScript with Promises, you already know the model:
// start work, keep going, come back when it's done. C#'s version uses
// `Task` instead of `Promise` and the SAME `async`/`await` keywords.
//
//   JavaScript                        C#
//   --------------------------------  ------------------------------------
//   async function fetchUser() {      async Task<User> FetchUserAsync() {
//     const res = await fetch(...)      var res = await Fetch(...);
//     return res.json();                return await res.Content.Read();
//   }                                  }
//   Promise<T>                         Task<T>
//   Promise.all([...])                 Task.WhenAll(...)
//   Promise.race([...])                Task.WhenAny(...)
//
// One crucial difference: in JavaScript, awaiting blocks nothing — the
// event loop keeps running. In C#, `await` also doesn't block the thread,
// BUT a synchronous "wait" (`.Result`, `.Wait()`) CAN deadlock or stall
// your app. Rule: async all the way down — never block on async code.
//
// Everything here runs OFFLINE: "I/O" is simulated with Task.Delay.
// Run with `dotnet run`.
// ============================================================================

// ----------------------------------------------------------------------------
// Concept #1: Your first async method
// ----------------------------------------------------------------------------
// `async Task<string>` = "returns a string, eventually" — a Promise<string>.
// The method body runs when awaited; `await Task.Delay` pauses THIS method
// (not the thread) — like `await new Promise(r => setTimeout(r, ms))`.
string greeting = await GreetAsync("world");
Console.WriteLine(greeting);

// ----------------------------------------------------------------------------
// Concept #2: Running work in parallel — Task.WhenAll
// ----------------------------------------------------------------------------
// JavaScript: `const results = await Promise.all([p1, p2, p3])`
// C#:         `string[] results = await Task.WhenAll(t1, t2, t3)`
//
// Start all three "downloads" FIRST (they begin running the moment the
// Task is created), then await them together. Total time ≈ the slowest,
// not the sum.
DateTime start = DateTime.UtcNow;

Task<string> download1 = DownloadAsync("file1.zip", 300);
Task<string> download2 = DownloadAsync("file2.zip", 200);
Task<string> download3 = DownloadAsync("file3.zip", 100);

// Await the ARRAY of tasks — WhenAll gives you Task<string[]>:
string[] results = await Task.WhenAll(download1, download2, download3);

int elapsed = (int)(DateTime.UtcNow - start).TotalMilliseconds;
Console.WriteLine($"Downloaded {results.Length} files in ~{elapsed}ms (parallel, not 600ms)");
foreach (string result in results)
{
    Console.WriteLine($"  {result}");
}

// ----------------------------------------------------------------------------
// Concept #3: Task.WhenAny — first one wins
// ----------------------------------------------------------------------------
// JavaScript: `await Promise.race([...])`
Task<string> first = await Task.WhenAny(
    DownloadAsync("slow.zip", 500),
    DownloadAsync("fast.zip", 100));
Console.WriteLine($"\nFirst to finish: {first.Result}");
// Note `.Result` here is safe-ish because WhenAny guarantees `first` is
// COMPLETE — reading a completed task never blocks. (Never do this on an
// incomplete task in general code.)

// ----------------------------------------------------------------------------
// Concept #4: Exceptions flow through await — try/catch works
// ----------------------------------------------------------------------------
// JavaScript: try { await fetch(...) } catch (e) { ... }
// C#:         identical shape.
try
{
    await FailAsync();
}
catch (InvalidOperationException ex)
{
    // The exception is re-thrown AT THE AWAIT POINT — exactly like a
    // rejected promise surfacing at the await.
    Console.WriteLine($"\nCaught: {ex.Message}");
}

// ----------------------------------------------------------------------------
// Concept #5: Async methods can call each other
// ----------------------------------------------------------------------------
// An async method can await other async methods. The "async all the way
// down" rule: if your method awaits, mark it async and return Task/Task<T>.
await ProcessOrderAsync("ORD-42");

// ----------------------------------------------------------------------------
// Recap
// ----------------------------------------------------------------------------
//   - Task ≈ Promise; Task<T> ≈ Promise<T>
//   - await pauses the method, not the thread
//   - Task.WhenAll ≈ Promise.all; Task.WhenAny ≈ Promise.race
//   - exceptions surface at the await — use try/catch
//   - NEVER block with .Result/.Wait() on incomplete tasks
//
// Next up: Course 4 — Exception Handling.
// ============================================================================
// Method definitions (after top-level statements)
// ============================================================================

async Task<string> GreetAsync(string name)
{
    // Simulate a tiny bit of async work (like a microservice hop):
    await Task.Delay(50);
    return $"Hello, {name}! (from an async method)";
}

async Task<string> DownloadAsync(string fileName, int milliseconds)
{
    // Task.Delay is the offline stand-in for real I/O (network, disk):
    await Task.Delay(milliseconds);
    return $"{fileName} downloaded";
}

async Task FailAsync()
{
    await Task.Delay(10);
    // Throwing inside an async method is like `throw` inside an async
    // function — it produces a faulted Task, surfaced at the await.
    await Task.CompletedTask;
    throw new InvalidOperationException("Simulated failure");
}

async Task ProcessOrderAsync(string orderId)
{
    Console.WriteLine($"\nProcessing {orderId}...");

    // Sequential awaits: each waits for the previous — like chained
    // awaits in JavaScript.
    await Task.Delay(50);
    Console.WriteLine($"  Validated {orderId}");

    await Task.Delay(50);
    Console.WriteLine($"  Charged payment for {orderId}");

    await Task.Delay(50);
    Console.WriteLine($"  Shipped {orderId}");
}
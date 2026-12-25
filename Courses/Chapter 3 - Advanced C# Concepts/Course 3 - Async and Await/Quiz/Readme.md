# Course 3 - Async and Await: Quiz

## How the quiz works

This folder contains an xUnit test project. Each test verifies your understanding of async/await.

## Your task

1. Open `AsyncTasks.cs` — six async methods to implement
2. Read `AsyncTasksTests.cs` to understand the exact expected behavior
3. Run `dotnet test` from this directory to verify your answers

## What the tests check

| Test | What you must implement |
| --- | --- |
| `FetchValueAsync_ReturnsAfterDelay` | `Task.Delay` + returning `Task<string>` |
| `RunAllAsync_RunsInParallel` | Starting tasks first, then `Task.WhenAll` (verified by elapsed time) |
| `FailAsync_ThrowsAtAwait` | Throwing inside an async method |
| `ProcessAsync_ChainsAsyncWork` | An async method awaiting another async method |
| `FastestAsync_FindsFirstCompleted` | `Task.WhenAny` |
| `CancelAfterAsync_RespectsCancellation` | Passing a `CancellationToken` through to `Task.Delay` |

## Topics covered

- `async` and `await` keywords
- `Task` and `Task<T>`
- Calling async methods

## How to run

```bash
dotnet test
```

## Next steps

Once all tests pass, proceed to [Course 4](../Course%204%20-%20Exception%20Handling/Readme.md).
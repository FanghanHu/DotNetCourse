// ============================================================================
// Chapter 1 Final Project — YOUR TASK: fill in the missing code below.
// ============================================================================
// This is the FINAL PROJECT for Chapter 1. It combines everything you've
// learned:
//   - Variables and data types (Course 2)
//   - Control flow: if/switch/loops (Course 3)
//   - Collections: List<T> and enums (Course 4)
//   - String formatting (Course 1)
//
// Each method below is a stub that throws NotImplementedException. Your job
// is to replace each stub with real code so that the tests in
// `TaskManagerTests.cs` pass.
//
// The data model (Task class and Priority enum) is in `Task.cs` — read it
// first so you know what properties are available.
//
// When you think you're done, run:
//
//     dotnet test
//
// All tests must pass. Good luck!
// ============================================================================

namespace TaskTracker;

public static class TaskManager
{
    // ----------------------------------------------------------------------------
    // TODO #1: AddTask
    // ----------------------------------------------------------------------------
    // Add a new task to the list with the given title and priority.
    // The task's Id should be `tasks.Count + 1` (so the first task gets ID 1,
    // the second gets ID 2, etc.). IsComplete should be false.
    //
    // Return the new Task so the caller can use it.
    //
    // Example: AddTask(tasks, "Buy milk", Priority.High)
    //   → creates Task { Id = 1, Title = "Buy milk", Priority = High, IsComplete = false }
    //   → adds it to `tasks`
    //   → returns the new Task
    //
    // Hint: use `new Task(...)` — see Task.cs for the constructor.
    // ----------------------------------------------------------------------------
    public static Task AddTask(List<Task> tasks, string title, Priority priority)
    {
        throw new NotImplementedException();
    }

    // ----------------------------------------------------------------------------
    // TODO #2: FindTask
    // ----------------------------------------------------------------------------
    // Find and return the task with the given ID. If no task has that ID,
    // return null.
    //
    // Hint: `List<T>.Find(predicate)` returns the first matching element
    // or null — like Array.find() in JavaScript.
    // ----------------------------------------------------------------------------
    public static Task? FindTask(List<Task> tasks, int id)
    {
        throw new NotImplementedException();
    }

    // ----------------------------------------------------------------------------
    // TODO #3: MarkComplete
    // ----------------------------------------------------------------------------
    // Find the task with the given ID and set its IsComplete property to true.
    // Return true if the task was found and marked complete, false if no task
    // with that ID exists.
    //
    // Hint: use FindTask to locate the task, then set IsComplete = true.
    // ----------------------------------------------------------------------------
    public static bool MarkComplete(List<Task> tasks, int id)
    {
        throw new NotImplementedException();
    }

    // ----------------------------------------------------------------------------
    // TODO #4: RemoveTask
    // ----------------------------------------------------------------------------
    // Remove the task with the given ID from the list.
    // Return true if the task was found and removed, false if no task with
    // that ID exists.
    //
    // Hint: use FindTask to locate the task, then `tasks.Remove(task)`.
    // ----------------------------------------------------------------------------
    public static bool RemoveTask(List<Task> tasks, int id)
    {
        throw new NotImplementedException();
    }

    // ----------------------------------------------------------------------------
    // TODO #5: FilterByPriority
    // ----------------------------------------------------------------------------
    // Return a new list containing only the tasks that have the given priority.
    // Do NOT modify the original list.
    //
    // Example: FilterByPriority(tasks, Priority.High)
    //   → returns a new List<Task> with only the High-priority tasks
    //
    // Hint: create a new list, loop through `tasks`, and add matching tasks.
    // Or use LINQ: `tasks.Where(t => t.Priority == priority).ToList()`.
    // ----------------------------------------------------------------------------
    public static List<Task> FilterByPriority(List<Task> tasks, Priority priority)
    {
        throw new NotImplementedException();
    }

    // ----------------------------------------------------------------------------
    // TODO #6: FormatTask
    // ----------------------------------------------------------------------------
    // Return a formatted string for a task in this exact format:
    //
    //   "{Id}. [{X or space}] {Title} ({Priority})"
    //
    // Where [X] means complete and [ ] means incomplete (note the space
    // inside the brackets for incomplete).
    //
    // Examples:
    //   FormatTask(task1) → "1. [ ] Buy milk (High)"
    //   FormatTask(task2) → "2. [X] Walk dog (Low)"
    //
    // Hint: use string interpolation and a ternary operator:
    //   IsComplete ? "[X]" : "[ ]"
    //
    // Note: Task.ToString() already does this — you could also just call
    // `task.ToString()` or use string interpolation with `{task}`.
    // ----------------------------------------------------------------------------
    public static string FormatTask(Task task)
    {
        throw new NotImplementedException();
    }
}
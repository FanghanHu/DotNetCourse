// ============================================================================
// Chapter 1 Final Project — Task Manager Tests
// ============================================================================
// These tests verify that your TaskManager methods work correctly.
// Do NOT modify this file — only fill in the stubs in `TaskManager.cs`.
//
// Run the tests with:
//     dotnet test
//
// Each test corresponds to one TODO in TaskManager.cs. Read the test to
// understand what the method should do, then implement it.
// ============================================================================

namespace TaskTracker.Tests;

public class TaskManagerTests
{
    // ----------------------------------------------------------------------------
    // Test 1: AddTask
    // ----------------------------------------------------------------------------
    // AddTask should create a new task with the correct Id, Title, Priority,
    // and IsComplete = false, then add it to the list and return it.
    [Fact]
    public void AddTask_CreatesTaskWithCorrectProperties()
    {
        List<Task> tasks = new();

        Task result = TaskManager.AddTask(tasks, "Buy milk", Priority.High);

        // The returned task should have the right properties
        Assert.Equal(1, result.Id);           // first task → ID 1
        Assert.Equal("Buy milk", result.Title);
        Assert.Equal(Priority.High, result.Priority);
        Assert.False(result.IsComplete);

        // The task should also be in the list
        Assert.Single(tasks);
        Assert.Same(result, tasks[0]);

        // Add a second task — IDs should increment
        Task second = TaskManager.AddTask(tasks, "Walk dog", Priority.Low);
        Assert.Equal(2, second.Id);
        Assert.Equal(2, tasks.Count);
    }

    // ----------------------------------------------------------------------------
    // Test 2: FindTask
    // ----------------------------------------------------------------------------
    // FindTask should return the task with the given ID, or null if not found.
    [Fact]
    public void FindTask_ReturnsTaskWithMatchingId()
    {
        List<Task> tasks = new();
        TaskManager.AddTask(tasks, "Task A", Priority.High);
        TaskManager.AddTask(tasks, "Task B", Priority.Medium);
        TaskManager.AddTask(tasks, "Task C", Priority.Low);

        Task? found = TaskManager.FindTask(tasks, 2);

        Assert.NotNull(found);
        Assert.Equal("Task B", found.Title);
        Assert.Equal(Priority.Medium, found.Priority);

        // Non-existent ID should return null
        Assert.Null(TaskManager.FindTask(tasks, 999));
    }

    // ----------------------------------------------------------------------------
    // Test 3: MarkComplete
    // ----------------------------------------------------------------------------
    // MarkComplete should find the task by ID and set IsComplete = true.
    // Returns true if found, false otherwise.
    [Fact]
    public void MarkComplete_SetsIsCompleteToTrue()
    {
        List<Task> tasks = new();
        TaskManager.AddTask(tasks, "Buy milk", Priority.High);
        TaskManager.AddTask(tasks, "Walk dog", Priority.Low);

        bool result = TaskManager.MarkComplete(tasks, 1);

        Assert.True(result);
        Assert.True(tasks[0].IsComplete);
        Assert.False(tasks[1].IsComplete); // second task unaffected

        // Non-existent ID should return false
        Assert.False(TaskManager.MarkComplete(tasks, 999));
    }

    // ----------------------------------------------------------------------------
    // Test 4: RemoveTask
    // ----------------------------------------------------------------------------
    // RemoveTask should find the task by ID and remove it from the list.
    // Returns true if found, false otherwise.
    [Fact]
    public void RemoveTask_RemovesTaskFromList()
    {
        List<Task> tasks = new();
        TaskManager.AddTask(tasks, "Task A", Priority.High);
        TaskManager.AddTask(tasks, "Task B", Priority.Medium);
        TaskManager.AddTask(tasks, "Task C", Priority.Low);

        bool result = TaskManager.RemoveTask(tasks, 2);

        Assert.True(result);
        Assert.Equal(2, tasks.Count); // one removed
        Assert.Equal("Task A", tasks[0].Title);
        Assert.Equal("Task C", tasks[1].Title); // Task B is gone

        // Non-existent ID should return false
        Assert.False(TaskManager.RemoveTask(tasks, 999));
        Assert.Equal(2, tasks.Count); // list unchanged
    }

    // ----------------------------------------------------------------------------
    // Test 5: FilterByPriority
    // ----------------------------------------------------------------------------
    // FilterByPriority should return a new list with only tasks matching the
    // given priority. The original list should not be modified.
    [Fact]
    public void FilterByPriority_ReturnsOnlyMatchingTasks()
    {
        List<Task> tasks = new();
        TaskManager.AddTask(tasks, "High 1", Priority.High);
        TaskManager.AddTask(tasks, "Medium 1", Priority.Medium);
        TaskManager.AddTask(tasks, "High 2", Priority.High);
        TaskManager.AddTask(tasks, "Low 1", Priority.Low);

        List<Task> highPriority = TaskManager.FilterByPriority(tasks, Priority.High);

        Assert.Equal(2, highPriority.Count);
        Assert.Equal("High 1", highPriority[0].Title);
        Assert.Equal("High 2", highPriority[1].Title);

        // Original list should be unchanged
        Assert.Equal(4, tasks.Count);

        // Filter for a priority with no matches
        List<Task> none = TaskManager.FilterByPriority(tasks, Priority.Medium);
        // Wait, there IS a Medium task. Let me check...
        Assert.Single(none);
        Assert.Equal("Medium 1", none[0].Title);
    }

    // ----------------------------------------------------------------------------
    // Test 6: FormatTask
    // ----------------------------------------------------------------------------
    // FormatTask should return a string in the format:
    //   "{Id}. [{X or space}] {Title} ({Priority})"
    // ============================================================================
    [Fact]
    public void FormatTask_ReturnsCorrectFormat()
    {
        Task incomplete = new(1, "Buy milk", Priority.High);
        Task complete = new(2, "Walk dog", Priority.Low) { IsComplete = true };

        Assert.Equal("1. [ ] Buy milk (High)", TaskManager.FormatTask(incomplete));
        Assert.Equal("2. [X] Walk dog (Low)", TaskManager.FormatTask(complete));
    }
}
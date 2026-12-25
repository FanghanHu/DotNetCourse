// ============================================================================
// Chapter 1 Final Project — Task Tracker (Program.cs)
// ============================================================================
// A console application that combines everything from Chapter 1:
//   - Variables and data types (Course 2)
//   - Control flow: if/switch/loops (Course 3)
//   - Collections: List<T> and enums (Course 4)
//   - Console I/O with string interpolation (Course 1)
//
// The app runs a menu loop: the user picks an option, the app responds,
// and repeats until they choose to exit. Read Task.cs first to see the
// data model, then walk through this file top to bottom.
// ============================================================================

using TaskTracker;
// `Task` is ambiguous: .NET also has System.Threading.Tasks.Task (for async
// work, covered in Chapter 3). This alias tells the compiler which one we
// mean — like importing a name explicitly in JavaScript to avoid a clash.
using TaskItem = TaskTracker.Task;

// ----------------------------------------------------------------------------
// The in-memory "database": a List<TaskItem>.
// Lists are reference types, so every method below can modify this list
// without passing it around — a simple pattern for small apps.
// ----------------------------------------------------------------------------
List<TaskItem> tasks = new List<TaskItem>();
int nextId = 1;   // auto-incrementing ID counter

// ----------------------------------------------------------------------------
// Main loop: show the menu, read the choice, act on it, repeat.
// `while (true)` + `return` is the standard C# pattern for menu loops —
// there is no built-in "exit" for loops other than break/return.
// ----------------------------------------------------------------------------
while (true)
{
    ShowMenu();
    string? choice = Console.ReadLine();

    // `switch` on a string — C# allows matching string constants.
    // Matching is exact and case-sensitive, so we lowercase the input first
    // (JavaScript's switch also matches exactly, so this is familiar).
    switch (choice?.Trim().ToLowerInvariant())
    {
        case "1":
            AddTask(tasks, ref nextId);
            break;
        case "2":
            ListTasks(tasks);
            break;
        case "3":
            MarkComplete(tasks);
            break;
        case "4":
            RemoveTask(tasks);
            break;
        case "5":
            FilterByPriority(tasks);
            break;
        case "6":
            Console.WriteLine("Goodbye!");
            return;   // exit the program
        default:
            Console.WriteLine("Invalid choice — pick 1-6.");
            break;
    }

    Console.WriteLine();   // blank line between iterations
}

// ----------------------------------------------------------------------------
// Helper methods — one per menu option. In C# these are local functions
// (methods declared inside top-level statements); Chapter 2 shows how to
// organize them into classes.
// ----------------------------------------------------------------------------

void ShowMenu()
{
    Console.WriteLine("=== Task Tracker ===");
    Console.WriteLine("1. Add task");
    Console.WriteLine("2. List tasks");
    Console.WriteLine("3. Mark task complete");
    Console.WriteLine("4. Remove task");
    Console.WriteLine("5. Filter by priority");
    Console.WriteLine("6. Exit");
    Console.Write("Choice: ");
}

void AddTask(List<TaskItem> tasks, ref int nextId)
{
    Console.Write("Task title: ");
    string? title = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(title))
    {
        Console.WriteLine("Title cannot be empty — task not added.");
        return;
    }

    Console.Write("Priority (High/Medium/Low): ");
    string? priorityInput = Console.ReadLine();

    // Enum.TryParse converts a string to an enum value safely.
    // The `out` keyword returns a second value from the method — like
    // destructuring in JS: `const [ok, priority] = tryParse(...)`.
    if (!Enum.TryParse<Priority>(priorityInput, ignoreCase: true, out Priority priority))
    {
        Console.WriteLine("Unknown priority — defaulting to Medium.");
        priority = Priority.Medium;
    }

    tasks.Add(new TaskItem(nextId, title.Trim(), priority));
    Console.WriteLine($"Added task #{nextId}: {title}");
    nextId++;   // the `ref` keyword lets this method modify the caller's variable
}

void ListTasks(List<TaskItem> tasks)
{
    if (tasks.Count == 0)
    {
        Console.WriteLine("No tasks yet — add one first!");
        return;
    }

    foreach (TaskItem task in tasks)
    {
        Console.WriteLine(task);   // ToString() is called automatically
    }
}

void MarkComplete(List<TaskItem> tasks)
{
    Console.Write("Task ID to complete: ");
    if (!int.TryParse(Console.ReadLine(), out int id))
    {
        Console.WriteLine("That's not a number.");
        return;
    }

    // Find the task with this ID. `Find` returns null if nothing matches —
    // like Array.find() in JavaScript.
    TaskItem? task = tasks.Find(t => t.Id == id);

    if (task is null)
    {
        Console.WriteLine($"No task with ID {id}.");
        return;
    }

    task.IsComplete = true;
    Console.WriteLine($"Marked complete: {task.Title}");
}

void RemoveTask(List<TaskItem> tasks)
{
    Console.Write("Task ID to remove: ");
    if (!int.TryParse(Console.ReadLine(), out int id))
    {
        Console.WriteLine("That's not a number.");
        return;
    }

    TaskItem? task = tasks.Find(t => t.Id == id);

    if (task is null)
    {
        Console.WriteLine($"No task with ID {id}.");
        return;
    }

    tasks.Remove(task);
    Console.WriteLine($"Removed: {task.Title}");
}

void FilterByPriority(List<TaskItem> tasks)
{
    Console.Write("Priority to filter by (High/Medium/Low): ");
    string? input = Console.ReadLine();

    if (!Enum.TryParse<Priority>(input, ignoreCase: true, out Priority priority))
    {
        Console.WriteLine("Unknown priority.");
        return;
    }

    // Loop through and print every matching task.
    bool any = false;
    foreach (TaskItem task in tasks)
    {
        if (task.Priority == priority)
        {
            Console.WriteLine(task);
            any = true;
        }
    }

    if (!any)
    {
        Console.WriteLine($"No tasks with {priority} priority.");
    }
}
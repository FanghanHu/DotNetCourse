// ============================================================================
// Chapter 1 Final Project — Task.cs
// ============================================================================
// The data model for a single task. This is a simple `class` — a blueprint
// for objects with fields (data) and, later in Chapter 2, methods.
//
// JavaScript equivalent:
//   class Task {
//     constructor(id, title, priority) {
//       this.id = id;
//       this.title = title;
//       this.priority = priority;
//       this.isComplete = false;
//     }
//   }
// ============================================================================

namespace TaskTracker;

// ----------------------------------------------------------------------------
// An enum (enumeration) is a type whose values are a fixed set of named
// constants. JavaScript has no built-in enum; the closest pattern is a
// frozen object: `const Priority = { High: 0, Medium: 1, Low: 2 }`.
// ----------------------------------------------------------------------------
public enum Priority
{
    High,
    Medium,
    Low
}

public class Task
{
    // Properties: C#'s version of object fields, but with getter/setter
    // machinery built in. `{ get; set; }` means "readable and writable".
    public int Id { get; set; }
    public string Title { get; set; }
    public Priority Priority { get; set; }
    public bool IsComplete { get; set; }

    // A constructor runs when you create a new Task — like a JS class
    // constructor. The `this.` prefix refers to the current object.
    public Task(int id, string title, Priority priority)
    {
        Id = id;
        Title = title;
        Priority = priority;
        IsComplete = false;   // new tasks start incomplete
    }

    // Override ToString so printing a Task shows something useful.
    // (Chapter 2 covers this in depth.)
    public override string ToString()
    {
        string status = IsComplete ? "[X]" : "[ ]";
        return $"{Id}. {status} {Title} ({Priority})";
    }
}
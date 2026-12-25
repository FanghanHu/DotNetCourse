# Chapter 1 Final Project - Console Task Tracker

## Project overview

Build a console-based **Task Tracker** application that combines all the concepts from Chapter 1:

- Variables and data types
- Control flow (conditionals and loops)
- Collections (lists and dictionaries)
- String formatting and console I/O

## What the application does

The Task Tracker lets a user:

1. **Add** a new task (with a title and priority)
2. **List** all tasks
3. **Mark** a task as complete
4. **Remove** a task
5. **Filter** tasks by priority (high, medium, low)
6. **Exit** the application

The application runs in a loop, prompting the user for input until they choose to exit.

## Requirements

### Data model

- Each task has:
  - A unique ID (integer, auto-incremented)
  - A title (string)
  - A priority (use an enum: `High`, `Medium`, `Low`)
  - A completion status (boolean)

### Features

1. **Add Task**
   - Prompt for title and priority
   - Add to a `List<Task>`
   - Confirm the task was added

2. **List Tasks**
   - Display all tasks with their ID, title, priority, and status
   - Use string interpolation for formatting
   - Mark completed tasks with `[X]` and incomplete with `[ ]`

3. **Mark Complete**
   - Prompt for task ID
   - Find the task in the list
   - Set its completion status to `true`
   - Confirm the update

4. **Remove Task**
   - Prompt for task ID
   - Remove the task from the list
   - Confirm the removal

5. **Filter by Priority**
   - Prompt for priority level
   - Display only tasks with that priority

6. **Main Menu Loop**
   - Display a menu with options 1-6
   - Use `switch` to handle user input
   - Loop until the user chooses to exit

## Starter code

This folder contains a complete reference solution:

- `TaskTracker/` — a console project scaffolded with `dotnet new console`
- `TaskTracker/Task.cs` — the `Task` class and `Priority` enum defining the data model
- `TaskTracker/Program.cs` — the main application loop with one helper method per menu option

> **Tip:** Try building it yourself from the Requirements section above before
> comparing with the reference solution. The code is heavily commented, and
> every concept maps back to a course in this chapter.

## How to run

```bash
cd TaskTracker
dotnet run
```

Then follow the menu: add a couple of tasks, list them, mark one complete,
filter by priority, remove one, and exit.

### Sample session

```
=== Task Tracker ===
1. Add task
2. List tasks
3. Mark task complete
4. Remove task
5. Filter by priority
6. Exit
Choice: 1
Task title: Buy milk
Priority (High/Medium/Low): High
Added task #1: Buy milk

=== Task Tracker ===
...
Choice: 2
1. [ ] Buy milk (High)
```

## Learning objectives

By completing this project, you will have practiced:

- Declaring and using variables of different types
- Creating and manipulating `List<T>`
- Using `switch` statements for menu handling
- Looping with `while` or `do-while`
- Reading user input with `Console.ReadLine()`
- String interpolation for formatted output
- Basic program structure and organization

## Next steps

After completing this project, you are ready for [Chapter 2 - Object-Oriented Programming in C#](../Chapter%202%20-%20Object-Oriented%20Programming%20in%20C%23/Readme.md).
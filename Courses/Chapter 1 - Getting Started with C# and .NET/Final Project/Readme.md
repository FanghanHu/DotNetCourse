# Chapter 1 Final Project - Task Manager Quiz

## Project overview

This is the **final test** for Chapter 1. It combines everything you've learned:

- Variables and data types (Course 2)
- Control flow: conditionals and loops (Course 3)
- Collections: `List<T>` and enums (Course 4)
- String formatting (Course 1)

Instead of building a console app from scratch, you'll fill in the missing code for a **Task Manager** — a set of methods that manage a list of tasks. Your job is to make the tests pass.

## How it works

This project uses a **test-driven** approach:

1. **Read the tests** in `TaskManagerTests.cs` to understand what each method should do
2. **Fill in the stubs** in `TaskManager.cs` — each method currently throws `NotImplementedException`
3. **Run the tests** with `dotnet test` to check your work
4. **Repeat** until all tests pass

The data model (`Task` class and `Priority` enum) is already defined in `Task.cs` — read it first so you know what properties are available.

## Requirements

### Data model (already provided)

Each task has:
- A unique ID (integer, auto-incremented)
- A title (string)
- A priority (enum: `High`, `Medium`, `Low`)
- A completion status (boolean)

### Methods to implement

1. **AddTask** — Create a new task with the next available ID, add it to the list, and return it
2. **FindTask** — Find a task by ID, or return `null` if not found
3. **MarkComplete** — Set a task's `IsComplete` to `true` by ID; return `true` if found
4. **RemoveTask** — Remove a task by ID; return `true` if found
5. **FilterByPriority** — Return a new list with only tasks matching a priority
6. **FormatTask** — Return a formatted string like `"1. [ ] Buy milk (High)"`

## Files

- `TaskTracker/Task.cs` — the data model (read this first!)
- `TaskTracker/TaskManager.cs` — **your task**: fill in the stub methods
- `TaskTracker/TaskManagerTests.cs` — the tests that verify your work (don't modify!)

## How to run the tests

```bash
cd TaskTracker
dotnet test
```

All six tests must pass. The tests will fail with `NotImplementedException` until you fill in the stubs.

## Learning objectives

By completing this project, you will have practiced:

- Creating and manipulating `List<T>`
- Using `enum` values
- Writing methods that return values and modify parameters
- Using `List<T>.Find()` and LINQ for searching
- String interpolation and ternary operators
- Reading and understanding unit tests

## Next steps

After completing this project, you are ready for [Chapter 2 - Object-Oriented Programming in C#](../Chapter%202%20-%20Object-Oriented%20Programming%20in%20C%23/Readme.md).
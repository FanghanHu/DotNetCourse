# Course 4 - Collections and Arrays

## What this course teaches

JavaScript developers work with arrays constantly. C# has arrays too, but the primary collection type is `List<T>` — a generic, dynamically-sized array. This course covers arrays, lists, and dictionaries, and how they compare to JavaScript arrays and `Map`.

By the end of this course, you will:

- Declare and use arrays (fixed size)
- Work with `List<T>` (dynamic size, generic)
- Use `Dictionary<TKey, TValue>` (key-value pairs)
- Iterate collections with `foreach` and LINQ basics

## Key concepts

| Concept | JavaScript equivalent | Notes |
| --- | --- | --- |
| `int[]` | `Array` | Fixed size, typed |
| `List<T>` | `Array` | Dynamic size, generic, primary collection type |
| `Dictionary<K,V>` | `Map` | Key-value pairs, hash-based lookup |
| `foreach` | `for...of` | Iterates any `IEnumerable<T>` |
| `.Count` or `.Length` | `.length` | `.Count` for `List<T>`, `.Length` for arrays |

## Example project

The `Example/` folder contains a console application that demonstrates:

1. Creating and indexing arrays
2. Creating and modifying `List<T>` (add, remove, insert)
3. Using `Dictionary<TKey, TValue>` for key-value storage
4. Iterating collections with `foreach`

Run it with:

```bash
dotnet run
```

## Quiz

The `Quiz/` folder contains an xUnit test project. You will fill in code to:

- Create and manipulate collections
- Use collection methods (`Add`, `Remove`, `Contains`)

Run the quiz with:

```bash
dotnet test
```

## Prerequisites

- Completion of [Course 3](../Course%203%20-%20Control%20Flow%20-%20Loops%20and%20Conditionals/Readme.md)

## Final Project

After completing this course, build the [Chapter Final Project](../Final%20Project/Readme.md) — a console Task Tracker that combines all Chapter 1 concepts.
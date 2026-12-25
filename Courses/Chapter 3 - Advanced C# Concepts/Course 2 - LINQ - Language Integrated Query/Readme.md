# Course 2 - LINQ - Language Integrated Query

## What this course teaches

LINQ (Language Integrated Query) is C#'s declarative way to query and transform collections. It's similar to array methods in JavaScript (`map`, `filter`, `reduce`) but more powerful and type-safe.

By the end of this course, you will:

- Use LINQ method syntax (`Where`, `Select`, `OrderBy`)
- Understand lazy vs eager evaluation
- Chain multiple LINQ operations
- Use `foreach` with LINQ results

## Key concepts

| Concept | JavaScript equivalent | Notes |
| --- | --- | --- |
| `.Where()` | `.filter()` | Filters elements by predicate |
| `.Select()` | `.map()` | Transforms elements |
| `.OrderBy()` | `.sort()` | Sorts by a key |
| `.FirstOrDefault()` | `.find()` | Returns first match or default |
| `.Count()` | `.length` or `.filter().length` | Counts matching elements |

## Example project

The `Example/` folder contains a console application that demonstrates:

1. Filtering a list with `Where`
2. Transforming with `Select`
3. Sorting with `OrderBy`
4. Combining multiple LINQ operations

Run it with:

```bash
dotnet run
```

## Quiz

The `Quiz/` folder contains an xUnit test project. You will fill in code to:

- Write LINQ queries
- Transform and filter collections

Run the quiz with:

```bash
dotnet test
```

## Prerequisites

- Completion of [Course 1](../Course%201%20-%20Generics%20and%20Type%20Parameters/Readme.md)

## Next steps

After completing this course, move on to [Course 3 - Async and Await](../Course%203%20-%20Async%20and%20Await/Readme.md).
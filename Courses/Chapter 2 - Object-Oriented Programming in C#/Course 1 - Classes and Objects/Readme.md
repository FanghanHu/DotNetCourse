# Course 1 - Classes and Objects

## What this course teaches

JavaScript uses object literals and prototype-based inheritance. C# uses *classes* — blueprints for creating objects with a defined structure. This course introduces classes, properties, methods, and constructors.

By the end of this course, you will:

- Define a class with properties and methods
- Create objects using constructors
- Understand the difference between fields and properties
- Use object initializers

## Key concepts

| Concept | JavaScript equivalent | Notes |
| --- | --- | --- |
| `class` | ES6 `class` | C# classes are statically typed |
| Properties | Getters/setters or plain properties | C# properties have explicit get/set accessors |
| Constructor | `constructor()` | Called with `new ClassName(...)` |
| Methods | Methods | Same concept, but typed parameters |
| `this` | `this` | Refers to the current instance |

## Example project

The `Example/` folder contains a console application that demonstrates:

1. Defining a `Person` class with properties (Name, Age)
2. Creating instances with constructors
3. Using object initializers (`new Person { Name = "Alice", Age = 30 }`)
4. Calling methods on objects

Run it with:

```bash
dotnet run
```

## Quiz

The `Quiz/` folder contains an xUnit test project. You will fill in code to:

- Define classes with properties and methods
- Create and use objects

Run the quiz with:

```bash
dotnet test
```

## Prerequisites

- Completion of [Chapter 1](../Readme.md) or equivalent C# basics

## Next steps

After completing this course, move on to [Course 2 - Inheritance and Polymorphism](../Course%202%20-%20Inheritance%20and%20Polymorphism/Readme.md).
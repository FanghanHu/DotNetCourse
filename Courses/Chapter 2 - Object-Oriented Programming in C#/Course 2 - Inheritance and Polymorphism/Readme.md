# Course 2 - Inheritance and Polymorphism

## What this course teaches

JavaScript uses prototype-based inheritance. C# uses class-based inheritance with single inheritance for classes (multiple inheritance for interfaces). This course covers base/derived classes, `virtual`/`override`, and polymorphism.

By the end of this course, you will:

- Create derived classes with `: BaseClass` syntax
- Override methods with `virtual` and `override`
- Understand method dispatch (which method gets called)
- Use `base` to call the parent constructor or methods

## Key concepts

| Concept | JavaScript equivalent | Notes |
| --- | --- | --- |
| Inheritance | `class Child extends Parent` | C# uses `: Parent`, single inheritance only |
| `virtual` | — | Method can be overridden in derived class |
| `override` | — | Overrides a `virtual` or `abstract` method |
| `base` | `super` | Calls the parent constructor or method |
| Polymorphism | Method overriding | Same concept, but requires `virtual`/`override` |

## Example project

The `Example/` folder contains a console application that demonstrates:

1. A base `Animal` class with a `Speak()` method
2. Derived classes (`Dog`, `Cat`) that override `Speak()`
3. A loop that calls `Speak()` on different animal types (polymorphism)

Run it with:

```bash
dotnet run
```

## Quiz

The `Quiz/` folder contains an xUnit test project. You will fill in code to:

- Create class hierarchies
- Override methods correctly

Run the quiz with:

```bash
dotnet test
```

## Prerequisites

- Completion of [Course 1](../Course%201%20-%20Classes%20and%20Objects/Readme.md)

## Next steps

After completing this course, move on to [Course 3 - Interfaces and Abstract Classes](../Course%203%20-%20Interfaces%20and%20Abstract%20Classes/Readme.md).
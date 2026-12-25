# Course 2 - Variables and Data Types: Example

## Overview

This example demonstrates C#'s static type system by showing how to declare variables, perform arithmetic, and understand value vs reference types.

## What you will see

1. Explicit type declarations (`int`, `double`, `string`, `bool`)
2. Type inference with `var`
3. Integer division vs floating-point division
4. String interpolation and formatting
5. A demonstration of value type copying vs reference type sharing

## How to run this example

```bash
dotnet run
```

## Key takeaways

- In C#, `int / int` produces an `int` (truncated), unlike JavaScript where `5 / 2` is `2.5`
- `var` does not mean "dynamic" — the type is fixed at compile time
- Value types (`int`, `double`, `struct`) are copied on assignment; reference types (`class`, `string`, arrays) share the same object

## Next steps

Return to the [course readme](../Readme.md) and complete the Quiz.
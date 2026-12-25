# Course 1 - Hello C# World - Your First Program: Example

## Overview

This example project introduces you to C# by printing messages to the console. It is intentionally minimal — the goal is to show you how to create, run, and understand a C# console application.

## What you will see

1. A top-level statement that prints "Hello, World!"
2. A variable declaration using `var` (type inferred)
3. String interpolation with `$"..."` syntax

## How to run this example

From this directory, run:

```bash
dotnet run
```

You should see:

```
Hello, World!
Hello, FanghanPC!
```

(The name will differ based on your system user.)

## What's happening under the hood

1. `dotnet run` compiles the C# code into an executable
2. The runtime executes the compiled code
3. `Console.WriteLine` writes to standard output (like `console.log` in Node.js)

## Next steps

After running this example, head back to the [course readme](../Readme.md) and complete the Quiz.
// ============================================================================
// Welcome to your first C# program!
// ============================================================================
// In JavaScript you would start a Node.js script with something like
// `console.log("Hello, World!");` and run it with `node app.js`.
//
// In C# the idea is almost the same:
//   - `Console.WriteLine(...)` is C#'s version of JavaScript's `console.log(...)`
//     (the only real difference: `Console.WriteLine` starts a NEW line after
//     printing, so you rarely need a manual `\n`).
//   - This file is called `Program.cs` — it is the "entry point" of the app,
//     a bit like `index.js` in Node.js.
//
// You can see two other concepts in this file as well: `var` (type inference,
// like JavaScript's `let`) and string interpolation (like template literals
// with backticks: `$"Hello, {name}!"` is C#'s `` `Hello, ${name}!` ``).
// Read the comments top-to-bottom — they explain every line.

// ----------------------------------------------------------------------------
// Concept #1: Writing output to the console
// ----------------------------------------------------------------------------
// `Console` is a built-in .NET class for talking to the computer's console
// window. `WriteLine` prints a line of text and then moves to the next line.
//
// JavaScript equivalent:  console.log("Hello, World!");
//
// Notice the semicolon at the end of the line. Unlike JavaScript, every C#
// statement MUST end with `;` — forgetting it is the #1 beginner error.
Console.WriteLine("Hello, World!");

// ----------------------------------------------------------------------------
// Concept #2: Declaring variables with `var`
// ----------------------------------------------------------------------------
// `var` tells the compiler: "figure out the type of this variable from the
// value on the right-hand side." The value here is text, so the compiler
// infers that `userName` is a `string`.
//
// JavaScript equivalent:  let userName = "Fanghan";
//
// The important difference from JavaScript: C# is a *statically typed*
// language. Once `userName` is a string, it can ONLY hold strings — you
// cannot reassign a number to it the way you could in JavaScript. The
// compiler catches that kind of mistake before the program ever runs,
// which is something JavaScript only does at runtime (if at all).
//
// Once created, a `var` variable can change value (that's why we don't use
// C#'s `const`), just like `let` in JavaScript.
var userName = Environment.UserName;

// ----------------------------------------------------------------------------
// Concept #3: String interpolation
// ----------------------------------------------------------------------------
// The `$` before the quote marks turns this string into an *interpolated*
// string. Anything inside `{ }` is evaluated (just like a variable) and
// pasted into the text.
//
// JavaScript equivalent:  `Hello, ${userName}!`
//
// C# also has a `string.Format` method and `+` concatenation, but string
// interpolation is the modern, most readable style — and it should feel
// instantly familiar if you've used template literals.
Console.WriteLine($"Hello, {userName}!");

// ----------------------------------------------------------------------------
// Concept #4: Running the program
// ----------------------------------------------------------------------------
// Back in your terminal, from this project's folder, run:
//
//     dotnet run
//
// Under the hood, `dotnet run`:
//   1. Compiles all the `.cs` files in this folder into an executable
//      (the C# source becomes machine code, like a build step)
//   2. Executes that executable on the .NET runtime
//
// Compare with Node.js: there is no separate "compile" step in JS — the
// runtime interprets/transpiles your code on the fly. C# is a compiled
// language, but the `dotnet` CLI hides the build details so the workflow
// feels just as simple.
//
// That's all there is to a console app: a file with statements, and a
// runtime that runs them top to bottom. Next course: variables and data
// types, where we'll go deeper into the type system.

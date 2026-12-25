// ============================================================================
// Course 2 (Chapter 2) — Classes and Objects
// ============================================================================
// JavaScript developers know objects: literals like `{ name: "Alice" }` and
// ES6 classes with `constructor` and methods. C# classes feel similar, but
// with three big differences:
//
//   1. They are STATICALLY TYPED — the shape is fixed at compile time.
//   2. Properties (with get/set) replace plain fields — like JS getters and
//      setters, but much more common.
//   3. Everything lives in a NAMESPACE and usually its own file.
//
// This file both runs a demo (top of the file) and defines the Person class
// (bottom of the file). That ordering is required when using top-level
// statements: the executable code must come BEFORE type declarations.
// Run with `dotnet run`.
// ============================================================================

// ----------------------------------------------------------------------------
// Concept #6: Creating objects with `new`
// ----------------------------------------------------------------------------
// `new Person(...)` calls the constructor — identical to JavaScript's
// `new Person(...)`.
Person alice = new Person("Alice", 30);
Console.WriteLine(alice.Describe());

// ----------------------------------------------------------------------------
// Concept #7: Object initializers
// ----------------------------------------------------------------------------
// C# lets you set properties right after `new`, like a JS object literal:
//   const bob = { ...basePerson, name: "Bob" }
// This works even without a matching constructor, as long as properties
// have public setters.
Person bob = new Person("Bob", 25) { Age = 26 };   // constructor, then override Age
Console.WriteLine(bob.Describe());

// ----------------------------------------------------------------------------
// Concept #8: Mutating through methods and properties
// ----------------------------------------------------------------------------
alice.HaveBirthday();
Console.WriteLine($"After birthday: {alice.Describe()}");

// Property assignment works like a JS field:
bob.Name = "Robert";
Console.WriteLine($"Renamed: {bob.Name}");

// But `Id` is private-set — this would NOT compile:
//   alice.Id = "hacked";   // ❌ Error: 'Id' has a private setter
// That's the compile-time enforcement JavaScript can't give you.

// ----------------------------------------------------------------------------
// Concept #9: Reference semantics (recap from Chapter 1)
// ----------------------------------------------------------------------------
// Objects are reference types: assigning copies the REFERENCE, not the object.
Person sameAsAlice = alice;
sameAsAlice.Age = 99;
Console.WriteLine($"alice.Age is now {alice.Age} — same object!");

// ----------------------------------------------------------------------------
// Recap
// ----------------------------------------------------------------------------
//   - class → blueprint; `new` → instance (like JS)
//   - properties `{ get; set; }` → typed fields with access control
//   - `private set` → enforced read-only (JS can't enforce this)
//   - constructors and methods → like JS, but typed
//   - object initializers → like object literals
//
// Next up: Course 2 — Inheritance and Polymorphism.
// ============================================================================
// The class definition BELOW the executable code. In real projects, classes
// usually live in their own files (like Person.cs) — see the Final Project
// folder for an example of that layout.
// ============================================================================

// ----------------------------------------------------------------------------
// Concept #1: Defining a class
// ----------------------------------------------------------------------------
// JavaScript equivalent:
//   class Person {
//     constructor(name, age) {
//       this.name = name;
//       this.age = age;
//     }
//     describe() {
//       return `${this.name} is ${this.age}`;
//     }
//   }
//
// C# version below. Notice: the class name is PascalCase, and so are
// properties and methods (JavaScript uses camelCase for methods).
public class Person
{
    // ----------------------------------------------------------------------------
    // Concept #2: Properties — C#'s version of fields + getters/setters
    // ----------------------------------------------------------------------------
    // `{ get; set; }` is "auto-implemented property": the compiler generates
    // a hidden backing field plus a getter and setter automatically.
    //
    // JavaScript equivalent: a public field, or a getter/setter pair if you
    // need validation. `get;` ≈ `get name() { ... }`, `set;` ≈ `set name(v)`.
    public string Name { get; set; }
    public int Age { get; set; }

    // ----------------------------------------------------------------------------
    // Concept #3: A read-only property
    // ----------------------------------------------------------------------------
    // `private set;` means only this class can change it — outside code can
    // only read. Like a JS field you promise not to touch, but ENFORCED.
    public string Id { get; private set; }

    // ----------------------------------------------------------------------------
    // Concept #4: Constructors
    // ----------------------------------------------------------------------------
    // Like a JS constructor, but the name must match the class exactly.
    public Person(string name, int age)
    {
        Name = name;
        Age = age;
        Id = Guid.NewGuid().ToString()[..8];   // random 8-char ID
    }

    // ----------------------------------------------------------------------------
    // Concept #5: Methods
    // ----------------------------------------------------------------------------
    // Typed parameters and a typed return value — like TypeScript methods,
    // checked at compile time.
    public string Describe()
    {
        return $"{Name} is {Age} years old (ID: {Id})";
    }

    // Methods can have logic, not just returns:
    public void HaveBirthday()
    {
        Age++;   // no `this.` needed when the name is unambiguous — like JS
    }
}
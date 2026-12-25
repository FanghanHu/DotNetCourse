// ============================================================================
// Chapter 2, Course 2 — Inheritance and Polymorphism
// ============================================================================
// JavaScript inheritance is prototype-based: `class Dog extends Animal`.
// C# inheritance is class-based and SINGLE: a class can extend only one
// parent class (`class Dog : Animal`). Interfaces (next course) provide
// the "multiple inheritance" escape hatch.
//
// The keyword pairs that make it work:
//   - `virtual` on the parent method  → "this can be overridden"
//   - `override` on the child method  → "I replace the parent's version"
//   - `base`                          → call the parent (like JS `super`)
//
// Executable demo code first (top-level statements rule), classes below.
// Run with `dotnet run`.
// ============================================================================

// ----------------------------------------------------------------------------
// Concept #1: Polymorphism — one call, many behaviors
// ----------------------------------------------------------------------------
// A `List<Animal>` holds Dogs, Cats, and Birds. Calling `Speak()` on each
// runs the RIGHT version for its actual type. This is polymorphism: the
// same message, different outcomes.
//
// JavaScript can do this too (method override + duck typing), but C#
// checks it at compile time — no "undefined is not a function" surprises.
List<Animal> animals = new List<Animal>
{
    new Dog("Rex"),
    new Cat("Whiskers"),
    new Bird("Tweety")
};

foreach (Animal animal in animals)
{
    // The compile-time type is Animal, but the RUNTIME type decides which
    // Speak() runs. This is "virtual dispatch".
    Console.WriteLine(animal.Speak());
}

// ----------------------------------------------------------------------------
// Concept #2: `base` — like JavaScript's `super`
// ----------------------------------------------------------------------------
Console.WriteLine();
Dog baseDemo = new Dog("Basey");
baseDemo.Introduce();   // Dog.Introduce calls base.Introduce via `base`

// ----------------------------------------------------------------------------
// Concept #3: Inheritance does NOT mean "is-a replacement only"
// ----------------------------------------------------------------------------
// A Dog IS an Animal, so anywhere an Animal is expected, a Dog works:
Animal asAnimal = new Dog("Rex");
Console.WriteLine($"\nAsAnimal.Legs = {asAnimal.Legs} (inherited property)");

// But you can't reach Dog-specific members through an Animal reference
// without casting — the compiler enforces the hierarchy:
//   asAnimal.Wag();   // ❌ Error: 'Animal' does not contain 'Wag'

// ----------------------------------------------------------------------------
// Recap
// ----------------------------------------------------------------------------
//   - `: Parent` → inherit (single inheritance only, unlike JS prototypes)
//   - `virtual` + `override` → overridable methods (required, no implicit)
//   - `base` → parent constructor/method (like JS `super`)
//   - polymorphism → one type, many behaviors, decided at runtime
//
// Next up: Course 3 — Interfaces and Abstract Classes.
// ============================================================================
// Class definitions (must come after top-level statements)
// ============================================================================

// ----------------------------------------------------------------------------
// Concept #4: The base class
// ----------------------------------------------------------------------------
public class Animal
{
    public string Name { get; }

    // A property inherited by every subclass — Dogs and Cats get Legs "for free".
    public int Legs { get; } = 4;

    public Animal(string name)
    {
        Name = name;
    }

    // `virtual` marks the method as overridable. Without it, a derived class
    // could declare a same-named method but it would HIDE the base method
    // instead of replacing it (a classic C# pitfall — the compiler even
    // warns you).
    public virtual string Speak()
    {
        return $"{Name} makes a generic animal sound.";
    }

    // A non-virtual method that derived classes can still call via `base`.
    public virtual void Introduce()
    {
        Console.WriteLine($"Hi, I'm {Name} the animal.");
    }
}

// ----------------------------------------------------------------------------
// Concept #5: Derived classes with `override`
// ----------------------------------------------------------------------------
// JavaScript equivalent:
//   class Dog extends Animal {
//     speak() { return `${this.name} says Woof!`; }
//   }
public class Dog : Animal
{
    public Dog(string name) : base(name)
    {
        // `: base(name)` calls the PARENT constructor — like JS `super(name)`.
        // Without it, the compiler uses a parameterless base constructor
        // (which Animal doesn't have, so it wouldn't compile).
    }

    // `override` replaces the parent's virtual method.
    public override string Speak()
    {
        return $"{Name} says Woof!";
    }

    // Dog-specific member — only reachable when the reference is a Dog.
    public void Wag()
    {
        Console.WriteLine($"{Name} wags tail happily!");
    }

    // Extending (not replacing) a base method: call `base` first, then add.
    public override void Introduce()
    {
        base.Introduce();   // like super.introduce() in JS
        Console.WriteLine($"(And I'm a good dog!)");
    }
}

public class Cat : Animal
{
    public Cat(string name) : base(name) { }

    public override string Speak()
    {
        return $"{Name} says Meow!";
    }
}

public class Bird : Animal
{
    public Bird(string name) : base(name) { }

    public override string Speak()
    {
        return $"{Name} tweets!";
    }
}
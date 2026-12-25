// ============================================================================
// Chapter 2, Course 3 — Interfaces and Abstract Classes
// ============================================================================
// An INTERFACE is a contract: a list of members that implementing classes
// MUST provide. If you've used TypeScript interfaces, this will feel
// familiar — except C# enforces them at compile time, permanently.
//
// An ABSTRACT CLASS is a partial blueprint: it can hold implemented
// members AND unimplemented (abstract) ones, but it can never be
// instantiated with `new`.
//
// Rule of thumb:
//   - Interface  → "can DO" capabilities (IDrawable, IComparable)
//   - Abstract   → "IS a" partial template (shared state + some behavior)
//
// Demo code first (top-level statements rule), types below.
// Run with `dotnet run`.
// ============================================================================

// ----------------------------------------------------------------------------
// Concept #1: Programming against an interface
// ----------------------------------------------------------------------------
// `IDrawable` is the contract. `Circle` and `Square` both implement it,
// so this loop works for ANY drawable — present or future. This is
// polymorphism via contracts, the backbone of dependency injection
// (Chapter 4).
List<IDrawable> drawables = new List<IDrawable>
{
    new Circle(5),
    new Square(4)
};

foreach (IDrawable drawable in drawables)
{
    drawable.Draw();   // compiler only knows IDrawable — runtime picks the class
}

// ----------------------------------------------------------------------------
// Concept #2: Interfaces enable "can-do" checks
// ----------------------------------------------------------------------------
// `is` tests whether an object implements an interface — like TypeScript's
// structural checks, but nominal (declared, not shape-based).
object thing = new Circle(1);

if (thing is IDrawable drawableThing)
{
    // Pattern matching combines the check AND the cast in one step.
    drawableThing.Draw();
}

// ----------------------------------------------------------------------------
// Concept #3: Abstract classes — partial templates
// ----------------------------------------------------------------------------
// `Animal` below is abstract: you can't `new Animal()`, but it provides
// shared state (Name) and shared behavior (Breathe), while forcing
// subclasses to implement Speak.
Dog fluffy = new Dog("Fluffy");
fluffy.Breathe();   // inherited concrete implementation
Console.WriteLine(fluffy.Speak());   // subclass implementation

// ----------------------------------------------------------------------------
// Concept #4: A class can implement MANY interfaces but extend ONE class
// ----------------------------------------------------------------------------
// `Robot` below extends no custom class (implicitly System.Object) but
// implements both IDrawable and IChargeable. This is C#'s answer to
// "multiple inheritance" — via interfaces only.
Robot robbie = new Robot();
robbie.Draw();
robbie.Charge();

// ----------------------------------------------------------------------------
// Recap
// ----------------------------------------------------------------------------
//   - interface → contract; implement with `: IName`; many allowed
//   - abstract class → partial template; one allowed; can't `new` it
//   - abstract members have NO body; derived classes MUST override
//   - interfaces = "can do"; abstract classes = "is a, partially"
//
// Next up: Course 4 — Records and Value Types.
// ============================================================================
// Type definitions (after top-level statements)
// ============================================================================

// ----------------------------------------------------------------------------
// Concept #5: Defining an interface
// ----------------------------------------------------------------------------
// TypeScript equivalent:
//   interface IDrawable {
//     draw(): void;
//   }
// Differences: C# interface members can have default implementations
// (C# 8+), and names conventionally start with `I`.
public interface IDrawable
{
    void Draw();
}

public interface IChargeable
{
    void Charge();
}

// ----------------------------------------------------------------------------
// Concept #6: Implementing interfaces
// ----------------------------------------------------------------------------
// The `: IDrawable` syntax after the class name. Every member MUST be
// implemented or the compiler errors — no silent gaps like JavaScript.
public class Circle : IDrawable
{
    public int Radius { get; }

    public Circle(int radius)
    {
        Radius = radius;
    }

    public void Draw()
    {
        Console.WriteLine($"Drawing a circle with radius {Radius}");
    }
}

public class Square : IDrawable
{
    public int Side { get; }

    public Square(int side)
    {
        Side = side;
    }

    public void Draw()
    {
        Console.WriteLine($"Drawing a square with side {Side}");
    }
}

// ----------------------------------------------------------------------------
// Concept #7: An abstract class
// ----------------------------------------------------------------------------
// `abstract` prevents instantiation and allows body-less members.
public abstract class Animal
{
    public string Name { get; }

    protected Animal(string name)   // protected: subclasses only
    {
        Name = name;
    }

    // Abstract member: NO body. Every concrete subclass MUST provide one.
    public abstract string Speak();

    // Concrete member: shared by all subclasses, free of charge.
    public void Breathe()
    {
        Console.WriteLine($"{Name} is breathing in... and out.");
    }
}

public class Dog : Animal
{
    public Dog(string name) : base(name) { }

    // `override` satisfies the abstract contract.
    public override string Speak()
    {
        return $"{Name} says Woof!";
    }
}

// ----------------------------------------------------------------------------
// Concept #8: Many interfaces, one (implicit) base class
// ----------------------------------------------------------------------------
public class Robot : IDrawable, IChargeable
{
    public void Draw()
    {
        Console.WriteLine("Drawing a robot: □‿□");
    }

    public void Charge()
    {
        Console.WriteLine("Robot charging at 5W...");
    }
}
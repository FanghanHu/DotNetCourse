// ============================================================================
// Chapter 2, Course 2 Quiz — Inheritance and Polymorphism
// ============================================================================
// Your job: complete the Shape hierarchy in `Shapes.cs` so that the tests
// below pass. Run `dotnet test` after each change to check your work.
//
// Hints:
//   - The Example project's `Program.cs` shows every concept you need.
//   - Do NOT modify the test assertions — only fill in `Shapes.cs`.
// ============================================================================

namespace Quiz;

public class ShapeTests
{
    // ----------------------------------------------------------------------------
    // Test 1: Polymorphism through a base-class list
    // ----------------------------------------------------------------------------
    // Each shape's Describe() must produce its own text. The test stores the
    // shapes in a List<Shape> and calls Describe() on each — the runtime type
    // must decide which override runs (virtual dispatch).
    [Fact]
    public void Describe_UsesPolymorphicDispatch()
    {
        List<Shape> shapes = new()
        {
            new Circle("Spot", 2),
            new Rectangle("Box", 3, 4)
        };

        Assert.Equal("Spot is a circle with radius 2", shapes[0].Describe());
        Assert.Equal("Box is a rectangle 3x4", shapes[1].Describe());
    }

    // ----------------------------------------------------------------------------
    // Test 2: The base class's default behavior
    // ----------------------------------------------------------------------------
    // Shape.Describe() returns just the Name. A plain Shape instance must
    // use this default — derived classes override it, but the base still works.
    [Fact]
    public void Describe_BaseClassReturnsName()
    {
        Shape shape = new Shape("Generic");

        Assert.Equal("Generic", shape.Describe());
    }

    // ----------------------------------------------------------------------------
    // Test 3: Area calculations (overridden virtual methods)
    // ----------------------------------------------------------------------------
    // Circle.Area() → π * r²  (use Math.PI * Radius * Radius)
    // Rectangle.Area() → width * height
    [Fact]
    public void Area_CalculatesPerShape()
    {
        Assert.Equal(Math.PI * 4, (double)new Circle("C", 2).Area(), precision: 6);
        Assert.Equal(12m, new Rectangle("R", 3, 4).Area());
    }

    // ----------------------------------------------------------------------------
    // Test 4: base constructor chaining
    // ----------------------------------------------------------------------------
    // Every shape has a Name set through the BASE constructor. The derived
    // constructors must forward it with `: base(name)`.
    [Fact]
    public void Name_IsSetByBaseConstructor()
    {
        Assert.Equal("Spot", new Circle("Spot", 1).Name);
        Assert.Equal("Box", new Rectangle("Box", 1, 1).Name);
    }

    // ----------------------------------------------------------------------------
    // Test 5: base method extension
    // ----------------------------------------------------------------------------
    // Shape.Describe() returns the Name. Circle OVERRIDES it but must still
    // build on the base behavior — the simplest way is to include the base
    // result inside the override. Here we just check the override's exact
    // output through a Shape-typed reference (upcasting).
    [Fact]
    public void Describe_WorksThroughBaseReference()
    {
        Shape asShape = new Circle("Rex", 5);   // upcast: Circle IS a Shape

        Assert.Equal("Rex is a circle with radius 5", asShape.Describe());
    }

    // ----------------------------------------------------------------------------
    // Test 6: Derived-class properties
    // ----------------------------------------------------------------------------
    // Circle exposes Radius; Rectangle exposes Width and Height. These are
    // members that only exist on the derived classes.
    [Fact]
    public void DerivedClasses_ExposeOwnProperties()
    {
        Circle circle = new Circle("C", 7);
        Assert.Equal(7, circle.Radius);

        Rectangle rectangle = new Rectangle("R", 3, 8);
        Assert.Equal(3, rectangle.Width);
        Assert.Equal(8, rectangle.Height);
    }
}
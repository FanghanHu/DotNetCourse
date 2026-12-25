// ============================================================================
// YOUR TASK: complete the Shape hierarchy below.
// ============================================================================
// The base class Shape is given. Your job is to derive Circle and Rectangle
// from it, using `: base(...)`, `virtual`, and `override` correctly.
// Read `ShapeTests.cs` for the exact expected behavior.
//
// When you think you're done, run:
//
//     dotnet test
//
// All six tests must pass. Good luck!
// ============================================================================

namespace Quiz;

// ----------------------------------------------------------------------------
// The base class — given, read it carefully.
// ----------------------------------------------------------------------------
public class Shape
{
    public string Name { get; }

    public Shape(string name)
    {
        Name = name;
    }

    // `virtual` = "derived classes MAY override this".
    public virtual string Describe()
    {
        return Name;
    }

    // A base implementation every shape must be able to compute.
    public virtual decimal Area()
    {
        return 0m;
    }
}

// ----------------------------------------------------------------------------
// TODO #1: Derive `Circle` from `Shape`.
//   - It needs a `Radius` property (int) and a constructor
//     Circle(string name, int radius) that forwards the name with `: base(name)`.
//   - Override Describe() to return "{Name} is a circle with radius {Radius}".
//   - Override Area() to return Math.PI * Radius * Radius (cast to decimal).
// ----------------------------------------------------------------------------
public class Circle : Shape
{
    public Circle(string name, int radius) : base(name)
    {
        // TODO #2: store the radius in a Radius property.
        _radius = radius;
    }

    // TODO #3: replace this stub with a proper `public int Radius { get; }`
    // property and update the constructor above to set it.
    public int Radius => _radius;

    private int _radius;

    // TODO #4: override Describe() and Area() here (replace the stubs).
    public override string Describe()
    {
        throw new NotImplementedException();
    }

    public override decimal Area()
    {
        throw new NotImplementedException();
    }
}

// ----------------------------------------------------------------------------
// TODO #5: Derive `Rectangle` from `Shape`.
//   - It needs `Width` and `Height` properties (decimal) and a constructor
//     Rectangle(string name, decimal width, decimal height) forwarding the
//     name with `: base(name)`.
//   - Override Describe() to return "{Name} is a rectangle {Width}x{Height}".
//   - Override Area() to return Width * Height.
// ----------------------------------------------------------------------------
public class Rectangle : Shape
{
    public Rectangle(string name, decimal width, decimal height) : base(name)
    {
        // TODO #6: store width and height in properties.
        _width = width;
        _height = height;
    }

    // TODO #7: replace these stubs with proper `public decimal Width { get; }`
    // and `public decimal Height { get; }` properties and update the
    // constructor above to set them.
    public decimal Width => _width;
    public decimal Height => _height;

    private decimal _width;
    private decimal _height;

    // TODO #8: override Describe() and Area() here (replace the stubs).
    public override string Describe()
    {
        throw new NotImplementedException();
    }

    public override decimal Area()
    {
        throw new NotImplementedException();
    }
}
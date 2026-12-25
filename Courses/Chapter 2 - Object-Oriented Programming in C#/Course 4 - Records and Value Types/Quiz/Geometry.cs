// ============================================================================
// YOUR TASK: complete the record and struct definitions below.
// ============================================================================
// The type signatures are given so the project compiles — your job is to
// replace the stub bodies with real implementations following the TODOs.
// Read `GeometryTests.cs` for the exact expected behavior.
//
// When you think you're done, run:
//
//     dotnet test
//
// All six tests must pass. Good luck!
// ============================================================================

namespace Quiz;

// ----------------------------------------------------------------------------
// TODO #1: `Point` should be a RECORD (not a class) with two int
// properties, X and Y, set through a constructor `Point(int x, int y)`.
//
// The concise record syntax does ALL of this in one line:
//   public record Point(int X, int Y);
//
// That gives you: value-based equality (==, Equals), init-only
// properties, a `with` expression for copies, and a generated ToString.
//
// The stub below is a CLASS with the right shape — it compiles, but the
// equality tests fail. Your first move: delete this whole class and
// replace it with the one-line record above. (If you leave it as a class,
// the `with` expression in Test 3 won't even compile — that's the
// compiler telling you Point needs to be a record.)
// ----------------------------------------------------------------------------
public class Point
{
    public int X { get; set; }
    public int Y { get; set; }

    public Point(int x, int y)
    {
        X = x;
        Y = y;
    }
}

// ----------------------------------------------------------------------------
// TODO #2: `Color` should stay a RECORD with three byte properties:
// R, G, B — constructor `Color(byte r, byte g, byte b)`.
//   - Assign the constructor parameters to the properties.
//   - Override ToString() to return "rgb({R},{G},{B})" (e.g. "rgb(255,128,0)").
// ----------------------------------------------------------------------------
public record Color
{
    public byte R { get; init; }
    public byte G { get; init; }
    public byte B { get; init; }

    public Color(byte r, byte g, byte b)
    {
        // TODO: assign the constructor parameters to the properties.
        throw new NotImplementedException();
    }

    // TODO: override ToString() to return the rgb(...) format.
    public override string ToString()
    {
        throw new NotImplementedException();
    }
}

// ----------------------------------------------------------------------------
// TODO #3: `Temperature` should be a STRUCT (value type) with:
//   - Degrees (double) — settable
//   - Scale (string) — settable
//   - constructor Temperature(double degrees, string scale)
//
// The stub below is a CLASS — change `class` to `struct` (and fix the
// property initializers structs don't allow), then assign the constructor
// parameters to the properties. The `struct` keyword is what makes
// assignment copy the data and gives free value-based equality.
// ----------------------------------------------------------------------------
public class Temperature
{
    public double Degrees { get; set; }
    public string Scale { get; set; } = "";

    public Temperature(double degrees, string scale)
    {
        // TODO: assign the constructor parameters to the properties.
        throw new NotImplementedException();
    }
}
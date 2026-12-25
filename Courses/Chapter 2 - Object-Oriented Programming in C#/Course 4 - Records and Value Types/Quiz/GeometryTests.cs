// ============================================================================
// Chapter 2, Course 4 Quiz — Records and Value Types
// ============================================================================
// Your job: complete the record and struct definitions in `Geometry.cs` so
// that the tests below pass. Run `dotnet test` after each change.
//
// Hints:
//   - The Example project's `Program.cs` shows every concept you need.
//   - Do NOT modify the test assertions — only fill in `Geometry.cs`.
// ============================================================================

namespace Quiz;

public class GeometryTests
{
    // ----------------------------------------------------------------------------
    // Test 1: Records have value-based equality
    // ----------------------------------------------------------------------------
    // Two Point records with the same coordinates must be equal — using ==,
    // Equals, AND Assert.Equal (xUnit uses the record's equality).
    [Fact]
    public void Point_ValueEquality()
    {
        Point p1 = new Point(1, 2);
        Point p2 = new Point(1, 2);

        Assert.True(p1 == p2);
        Assert.True(p1.Equals(p2));
        Assert.Equal(p1, p2);
    }

    // ----------------------------------------------------------------------------
    // Test 2: Different values are not equal
    // ----------------------------------------------------------------------------
    [Fact]
    public void Point_DifferentValuesNotEqual()
    {
        Point p1 = new Point(1, 2);
        Point p2 = new Point(9, 9);

        Assert.False(p1 == p2);
    }

    // ----------------------------------------------------------------------------
    // Test 3: Records are immutable (init-only)
    // ----------------------------------------------------------------------------
    // The `with` expression must create a COPY with the change applied,
    // leaving the original untouched.
    //
    // NOTE: `with` only works on records (and structs). With the starting
    // class stub this test will not compile — that's intentional: the
    // compiler error is your hint that Point must become a record.
    [Fact]
    public void Point_WithCreatesModifiedCopy()
    {
        Point original = new Point(1, 2);
        Point moved = original with { X = 10 };

        Assert.Equal(10, moved.X);
        Assert.Equal(2, moved.Y);
        Assert.Equal(1, original.X);   // original unchanged
    }

    // ----------------------------------------------------------------------------
    // Test 4: Records with a constructor and ToString
    // ----------------------------------------------------------------------------
    // Color is a record with R, G, B (byte). Its ToString must be
    // "rgb(255,128,0)" style: "rgb({R},{G},{B})".
    [Fact]
    public void Color_ToStringFormatsRgb()
    {
        Color color = new Color(255, 128, 0);

        Assert.Equal("rgb(255,128,0)", color.ToString());
    }

    // ----------------------------------------------------------------------------
    // Test 5: Structs are copied on assignment (value semantics)
    // ----------------------------------------------------------------------------
    // Temperature is a struct with Degrees (double) and Scale (string).
    // Assigning one to another and mutating the copy must NOT affect the
    // original — that's what makes it a value type.
    [Fact]
    public void Temperature_ValueTypeCopiesOnAssignment()
    {
        Temperature original = new Temperature(20, "C");
        Temperature copy = original;
        copy.Degrees = 100;

        Assert.Equal(20, original.Degrees);   // untouched
        Assert.Equal(100, copy.Degrees);
    }

    // ----------------------------------------------------------------------------
    // Test 6: Struct equality is also value-based
    // ----------------------------------------------------------------------------
    // Two Temperature structs with the same fields must be equal.
    // (Structs get value equality for free — unlike classes.)
    [Fact]
    public void Temperature_StructsCompareByValue()
    {
        Temperature t1 = new Temperature(20, "C");
        Temperature t2 = new Temperature(20, "C");

        Assert.Equal(t1, t2);
    }
}
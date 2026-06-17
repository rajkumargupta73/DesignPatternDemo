// =====================================================================
// BRIDGE  (Structural)
//
// Intent:   Decouple an abstraction from its implementation so the two
//           can vary INDEPENDENTLY.
// Analogy:  TV remote vs TV. Remote (touch, voice, regular) can change.
//           TV (Sony, Samsung, LG) can change. Either side evolves
//           without breaking the other.
// =====================================================================

namespace DesignPatterns.Structural.Bridge;

// IMPLEMENTATION side - the colour
public interface IColour { string Apply(); }
public class Red    : IColour { public string Apply() => "red";    }
public class Blue   : IColour { public string Apply() => "blue";   }
public class Green  : IColour { public string Apply() => "green";  }

// ABSTRACTION side - the shape (HAS-A IColour, not IS-A)
public abstract class Shape
{
    protected IColour Colour { get; }
    protected Shape(IColour colour) { Colour = colour; }
    public abstract string Draw();
}

public class Circle    : Shape
{
    public Circle(IColour c) : base(c) { }
    public override string Draw() => $"a {Colour.Apply()} circle";
}
public class Square    : Shape
{
    public Square(IColour c) : base(c) { }
    public override string Draw() => $"a {Colour.Apply()} square";
}
public class Triangle  : Shape
{
    public Triangle(IColour c) : base(c) { }
    public override string Draw() => $"a {Colour.Apply()} triangle";
}

public static class BridgeDemo
{
    public static void Run()
    {
        Shape[] gallery =
        {
            new Circle(new Red()),
            new Square(new Blue()),
            new Triangle(new Green()),
            new Circle(new Green()),    // mix and match at runtime
        };

        foreach (var s in gallery)
            Console.WriteLine($"  {s.Draw()}");

        Console.WriteLine();
        Console.WriteLine("3 shapes × 3 colours = 9 combinations, but only 6 classes.");
        Console.WriteLine("Without Bridge you'd inherit BOTH dimensions: RedCircle, BlueCircle,");
        Console.WriteLine("GreenCircle, RedSquare, BlueSquare, GreenSquare, RedTriangle, ...");
        Console.WriteLine("Adding a NEW colour or NEW shape never edits the other axis.");
    }
}

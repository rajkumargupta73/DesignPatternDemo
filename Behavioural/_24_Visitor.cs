// =====================================================================
// VISITOR  (Behavioural)
//
// Intent:   Represent an OPERATION over a structure. Add new operations
//           without changing the element classes.
// Analogy:  Tax inspector visiting houses / factories / farms. Calculates
//           tax differently per building type. Next year, a fire inspector
//           comes - same buildings, totally different operation.
// =====================================================================

namespace DesignPatterns.Behavioural.Visitor;

// 1. Element interface
public interface IShape
{
    void Accept(IShapeVisitor visitor);
}

// 2. Element classes - fixed, never change for new operations
public class Circle : IShape
{
    public double Radius { get; }
    public Circle(double r) { Radius = r; }
    public void Accept(IShapeVisitor v) => v.Visit(this);
}
public class Square : IShape
{
    public double Side { get; }
    public Square(double s) { Side = s; }
    public void Accept(IShapeVisitor v) => v.Visit(this);
}
public class RectangleShape : IShape
{
    public double Width  { get; }
    public double Height { get; }
    public RectangleShape(double w, double h) { Width = w; Height = h; }
    public void Accept(IShapeVisitor v) => v.Visit(this);
}

// 3. Visitor interface - one Visit() per element type
public interface IShapeVisitor
{
    void Visit(Circle c);
    void Visit(Square s);
    void Visit(RectangleShape r);
}

// 4. Concrete visitors - add a new one any time without touching elements
public class AreaCalculator : IShapeVisitor
{
    public double Total { get; private set; }
    public void Visit(Circle c)         => Total += Math.PI * c.Radius * c.Radius;
    public void Visit(Square s)         => Total += s.Side * s.Side;
    public void Visit(RectangleShape r) => Total += r.Width * r.Height;
}

public class XmlExporter : IShapeVisitor
{
    private readonly System.Text.StringBuilder _sb = new("<shapes>\n");
    public void Visit(Circle c)         => _sb.AppendLine($"  <circle r=\"{c.Radius}\"/>");
    public void Visit(Square s)         => _sb.AppendLine($"  <square side=\"{s.Side}\"/>");
    public void Visit(RectangleShape r) => _sb.AppendLine($"  <rect w=\"{r.Width}\" h=\"{r.Height}\"/>");
    public string Finish() => (_sb.AppendLine("</shapes>")).ToString();
}

public class JsonExporter : IShapeVisitor
{
    private readonly List<string> _items = new();
    public void Visit(Circle c)         => _items.Add($"{{\"type\":\"circle\",\"r\":{c.Radius}}}");
    public void Visit(Square s)         => _items.Add($"{{\"type\":\"square\",\"side\":{s.Side}}}");
    public void Visit(RectangleShape r) => _items.Add($"{{\"type\":\"rect\",\"w\":{r.Width},\"h\":{r.Height}}}");
    public string Finish() => "[\n  " + string.Join(",\n  ", _items) + "\n]";
}

public static class VisitorDemo
{
    public static void Run()
    {
        var shapes = new IShape[]
        {
            new Circle(2),
            new Square(3),
            new RectangleShape(4, 5),
        };

        // Operation 1 - compute total area
        var area = new AreaCalculator();
        foreach (var s in shapes) s.Accept(area);
        Console.WriteLine($"Total area = {area.Total:F2}");

        // Operation 2 - export to XML
        var xml = new XmlExporter();
        foreach (var s in shapes) s.Accept(xml);
        Console.WriteLine();
        Console.WriteLine("XML export:");
        Console.WriteLine(xml.Finish());

        // Operation 3 - export to JSON
        var json = new JsonExporter();
        foreach (var s in shapes) s.Accept(json);
        Console.WriteLine("JSON export:");
        Console.WriteLine(json.Finish());

        Console.WriteLine();
        Console.WriteLine("Three operations over the same shapes - no edit to Circle/Square/Rectangle.");
        Console.WriteLine("Want a PDF exporter? Add ONE class. No element class touches it.");
    }
}

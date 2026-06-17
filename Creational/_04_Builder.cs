// =====================================================================
// BUILDER  (Creational)
//
// Intent:   Separate the construction of a complex object from its
//           representation. Build it step by step with a fluent API.
// Analogy:  Custom pizza order: size -> crust -> sauce -> toppings -> bake.
// =====================================================================

namespace DesignPatterns.Creational.Builder;

// The product
public class Pizza
{
    public string Size       { get; init; } = "Medium";
    public string Crust      { get; init; } = "Thin";
    public bool   Cheese     { get; init; } = true;
    public List<string> Toppings { get; init; } = new();

    public override string ToString() =>
        $"{Size} {Crust} pizza, " +
        (Cheese ? "with cheese, " : "no cheese, ") +
        $"toppings: {(Toppings.Count == 0 ? "(plain)" : string.Join(", ", Toppings))}";
}

// The fluent BUILDER
public class PizzaBuilder
{
    private string _size  = "Medium";
    private string _crust = "Thin";
    private bool   _cheese = true;
    private readonly List<string> _toppings = new();

    public PizzaBuilder Size(string size)    { _size  = size;  return this; }
    public PizzaBuilder Crust(string crust)  { _crust = crust; return this; }
    public PizzaBuilder NoCheese()           { _cheese = false; return this; }
    public PizzaBuilder Add(string topping)  { _toppings.Add(topping); return this; }

    public Pizza Build() => new Pizza
    {
        Size = _size, Crust = _crust, Cheese = _cheese, Toppings = _toppings
    };
}

public static class BuilderDemo
{
    public static void Run()
    {
        var p1 = new PizzaBuilder()
            .Size("Large")
            .Crust("Stuffed")
            .Add("Pepperoni")
            .Add("Mushrooms")
            .Build();

        var p2 = new PizzaBuilder()
            .Size("Small")
            .Crust("Wholemeal")
            .NoCheese()
            .Add("Olives")
            .Build();

        var p3 = new PizzaBuilder().Build();   // pure defaults
        Console.WriteLine("Pizza 1: " + p1);
        Console.WriteLine("Pizza 2: " + p2);
        Console.WriteLine("Pizza 3: " + p3);

        Console.WriteLine();
        Console.WriteLine("Compare to: `new Pizza(\"Large\", \"Stuffed\", true,");
        Console.WriteLine("             new List<string>{\"Pepperoni\",\"Mushrooms\"})`");
        Console.WriteLine("With Builder the order doesn't matter and defaults are obvious.");
    }
}

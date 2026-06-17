// =====================================================================
// DesignPatterns_AllDemos - .NET 8 console app
// Every demo from the 5-session Design Patterns course in ONE project.
// Run:   dotnet run
// Pick a pattern by number (1-23) or type its name (e.g., "singleton").
// =====================================================================

using DesignPatterns.Creational.Singleton;
using DesignPatterns.Creational.FactoryMethod;
using DesignPatterns.Creational.AbstractFactory;
using DesignPatterns.Creational.Builder;
using DesignPatterns.Creational.Prototype;
using DesignPatterns.Creational.ObjectPool;
using DesignPatterns.Creational.DependencyInjection;
using DesignPatterns.Structural.Adapter;
using DesignPatterns.Structural.Facade;
using DesignPatterns.Structural.Decorator;
using DesignPatterns.Structural.Composite;
using DesignPatterns.Structural.Proxy;
using DesignPatterns.Structural.Bridge;
using DesignPatterns.Structural.Flyweight;
using DesignPatterns.Behavioural.Strategy;
using DesignPatterns.Behavioural.Observer;
using DesignPatterns.Behavioural.Command;
using DesignPatterns.Behavioural.State;
using DesignPatterns.Behavioural.Iterator;
using DesignPatterns.Behavioural.TemplateMethod;
using DesignPatterns.Behavioural.ChainOfResponsibility;
using DesignPatterns.Behavioural.Mediator;
using DesignPatterns.Behavioural.Memento;
using DesignPatterns.Behavioural.Visitor;
using DesignPatterns.Capstone;

// ---------------------------------------------------------------------
// MENU - maps a number AND a name to each demo's Run() method.
// ---------------------------------------------------------------------
var demos = new (string family, string name, Action run)[]
{
    // ---- Creational (Sessions 1 & 2) ----
    ("Creational",  "Singleton",            SingletonDemo.Run),
    ("Creational",  "Factory Method",       FactoryMethodDemo.Run),
    ("Creational",  "Abstract Factory",     AbstractFactoryDemo.Run),
    ("Creational",  "Builder",              BuilderDemo.Run),
    ("Creational",  "Prototype",            PrototypeDemo.Run),
    ("Creational",  "Object Pool",          ObjectPoolDemo.Run),
    ("Creational",  "Dependency Injection", DependencyInjectionDemo.Run),

    // ---- Structural (Session 3) ----
    ("Structural",  "Adapter",              AdapterDemo.Run),
    ("Structural",  "Facade",               FacadeDemo.Run),
    ("Structural",  "Decorator",            DecoratorDemo.Run),
    ("Structural",  "Composite",            CompositeDemo.Run),
    ("Structural",  "Proxy",                ProxyDemo.Run),
    ("Structural",  "Bridge",               BridgeDemo.Run),
    ("Structural",  "Flyweight",            FlyweightDemo.Run),

    // ---- Behavioural (Sessions 4 & 5) ----
    ("Behavioural", "Strategy",             StrategyDemo.Run),
    ("Behavioural", "Observer",             ObserverDemo.Run),
    ("Behavioural", "Command",              CommandDemo.Run),
    ("Behavioural", "State",                StateDemo.Run),
    ("Behavioural", "Iterator",             IteratorDemo.Run),
    ("Behavioural", "Template Method",      TemplateMethodDemo.Run),
    ("Behavioural", "Chain of Responsibility", ChainOfResponsibilityDemo.Run),
    ("Behavioural", "Mediator",             MediatorDemo.Run),
    ("Behavioural", "Memento",              MementoDemo.Run),
    ("Behavioural", "Visitor",              VisitorDemo.Run),

    // ---- Capstone (Session 5 - 5 patterns combined) ----
    ("Capstone",    "TextEditor Capstone",  TextEditorCapstoneDemo.Run),
};

// Single-arg mode: `dotnet run -- 7`  or  `dotnet run -- singleton`
if (args.Length > 0)
{
    RunByQuery(string.Join(' ', args));
    return;
}

// Interactive mode
while (true)
{
    PrintMenu();
    Console.Write("\nPick a number (or 'q' to quit): ");
    var input = Console.ReadLine()?.Trim();
    if (string.IsNullOrEmpty(input) ||
        input.Equals("q", StringComparison.OrdinalIgnoreCase) ||
        input.Equals("quit", StringComparison.OrdinalIgnoreCase))
    {
        Console.WriteLine("Goodbye!");
        return;
    }
    RunByQuery(input);
    Console.WriteLine("\n--- Press ENTER to return to the menu ---");
    Console.ReadLine();
}

// ---------------------------------------------------------------------
void PrintMenu()
{
    Console.Clear();
    Console.WriteLine("=========================================================");
    Console.WriteLine("  Design Patterns - all demos in ONE .NET 8 console app  ");
    Console.WriteLine("=========================================================");

    string? family = null;
    for (int i = 0; i < demos.Length; i++)
    {
        var d = demos[i];
        if (d.family != family)
        {
            family = d.family;
            Console.WriteLine();
            Console.WriteLine($"--- {family} ---");
        }
        Console.WriteLine($"  {i + 1,2}. {d.name}");
    }
    Console.WriteLine();
    Console.WriteLine("  q. Quit");
}

void RunByQuery(string query)
{
    // Try as a number first
    if (int.TryParse(query, out var idx) && idx >= 1 && idx <= demos.Length)
    {
        RunOne(demos[idx - 1]);
        return;
    }
    // Then as a (partial, case-insensitive) name match
    var matches = demos.Where(d =>
        d.name.Contains(query, StringComparison.OrdinalIgnoreCase)).ToList();
    if (matches.Count == 1) { RunOne(matches[0]); return; }
    if (matches.Count > 1)
    {
        Console.WriteLine($"\nMultiple matches for '{query}':");
        foreach (var m in matches) Console.WriteLine($"  - {m.name}");
        return;
    }
    Console.WriteLine($"\nNo demo matches '{query}'.");
}

void RunOne((string family, string name, Action run) demo)
{
    Console.WriteLine();
    Console.WriteLine("=========================================================");
    Console.WriteLine($"  {demo.family}  ::  {demo.name}");
    Console.WriteLine("=========================================================");
    Console.WriteLine();
    try
    {
        demo.run();
    }
    catch (Exception ex)
    {
        Console.WriteLine($"[!] Demo threw: {ex.GetType().Name}: {ex.Message}");
    }
}

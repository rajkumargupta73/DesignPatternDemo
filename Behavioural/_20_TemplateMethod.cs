// =====================================================================
// TEMPLATE METHOD  (Behavioural)
//
// Intent:   Define the skeleton of an algorithm in a base class, deferring
//           some STEPS to subclasses.
// Analogy:  Making a hot drink. Skeleton stays the same (boil -> brew ->
//           pour -> extras). Brew and Extras vary per drink.
// =====================================================================

namespace DesignPatterns.Behavioural.TemplateMethod;

public abstract class HotDrinkRecipe
{
    // THE TEMPLATE METHOD - skeleton is fixed, calls hooks for the rest.
    public void Make()
    {
        BoilWater();
        Brew();           // varies per drink
        PourIntoCup();
        AddExtras();      // varies per drink
        Console.WriteLine("  Enjoy!");
    }

    private void BoilWater()   => Console.WriteLine("  Boiling water...");
    private void PourIntoCup() => Console.WriteLine("  Pouring into cup");

    // Hooks the subclasses MUST fill in
    protected abstract void Brew();
    protected abstract void AddExtras();
}

public class Tea : HotDrinkRecipe
{
    protected override void Brew()      => Console.WriteLine("  Steeping tea bag");
    protected override void AddExtras() => Console.WriteLine("  Adding lemon");
}

public class Coffee : HotDrinkRecipe
{
    protected override void Brew()      => Console.WriteLine("  Dripping coffee");
    protected override void AddExtras() => Console.WriteLine("  Adding sugar & milk");
}

public class HotChocolate : HotDrinkRecipe
{
    protected override void Brew()      => Console.WriteLine("  Mixing cocoa powder");
    protected override void AddExtras() => Console.WriteLine("  Topping with marshmallows");
}

public static class TemplateMethodDemo
{
    public static void Run()
    {
        Console.WriteLine("Making tea:"); new Tea().Make();
        Console.WriteLine();
        Console.WriteLine("Making coffee:"); new Coffee().Make();
        Console.WriteLine();
        Console.WriteLine("Making hot chocolate:"); new HotChocolate().Make();

        Console.WriteLine();
        Console.WriteLine("Subclasses can ONLY fill in Brew + AddExtras.");
        Console.WriteLine("They cannot reorder Make() - that's the safety of Template Method.");
    }
}

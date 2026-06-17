// =====================================================================
// STRATEGY  (Behavioural)
//
// Intent:   Define a family of algorithms, encapsulate each, make them
//           INTERCHANGEABLE at runtime.
// Analogy:  Navigation app. Same destination, pick driving / walking /
//           cycling / transit. Swap the strategy, route changes.
// =====================================================================

namespace DesignPatterns.Behavioural.Strategy;

// 1. The strategy interface
public interface IDiscountStrategy
{
    decimal Apply(decimal price);
}

// 2. Concrete strategies
public class NoDiscount        : IDiscountStrategy
{
    public decimal Apply(decimal p) => p;
}
public class StudentDiscount   : IDiscountStrategy
{
    public decimal Apply(decimal p) => p * 0.90m;
}
public class BlackFridayDiscount : IDiscountStrategy
{
    public decimal Apply(decimal p) => p * 0.50m;
}

// 3. The Context delegates to the current strategy.
public class Cart
{
    private IDiscountStrategy _strategy = new NoDiscount();
    private readonly List<decimal> _items = new();

    public void SetStrategy(IDiscountStrategy s) => _strategy = s;
    public void Add(decimal price) => _items.Add(price);
    public decimal Subtotal() => _items.Sum();
    public decimal Total() => _strategy.Apply(Subtotal());
}

public static class StrategyDemo
{
    public static void Run()
    {
        var cart = new Cart();
        cart.Add(50);
        cart.Add(30);
        cart.Add(20);

        Console.WriteLine($"Subtotal: {cart.Subtotal():C}");

        // Swap strategies at runtime - same Cart, different algorithm.
        cart.SetStrategy(new NoDiscount());
        Console.WriteLine($"  Standard:        {cart.Total():C}");

        cart.SetStrategy(new StudentDiscount());
        Console.WriteLine($"  Student 10% off: {cart.Total():C}");

        cart.SetStrategy(new BlackFridayDiscount());
        Console.WriteLine($"  Black Friday:    {cart.Total():C}");

        Console.WriteLine();
        Console.WriteLine("Adding a new discount = new class. Cart never changes.");
    }
}

// =====================================================================
// ADAPTER  (Structural)
//
// Intent:   Convert one class's interface into another that clients expect.
// Analogy:  Travel plug. UK 3-pin laptop, European 2-pin socket. You can't
//           change the laptop or the wall - put an ADAPTER between them.
// =====================================================================

namespace DesignPatterns.Structural.Adapter;

// The interface our code wants to use
public interface IPaymentProcessor
{
    void Pay(decimal amount, string currency);
}

// A third-party class with a clunky API we can't modify
public class LegacyStripeApi
{
    public bool ChargeInCents(int cents, string currency, string description)
    {
        Console.WriteLine($"  [Stripe] Charged {cents}c {currency} -- {description}");
        return true;
    }
}

// THE ADAPTER - implements what WE want, wraps what we HAVE
public class StripeAdapter : IPaymentProcessor
{
    private readonly LegacyStripeApi _stripe = new();

    public void Pay(decimal amount, string currency)
    {
        int cents = (int)(amount * 100);
        _stripe.ChargeInCents(cents, currency, "Order payment");
    }
}

// A second adapter shows how easily we add another provider
public class PayPalApi
{
    public void MakePayment(string currency, decimal value) =>
        Console.WriteLine($"  [PayPal] {value} {currency} via PayPal");
}
public class PayPalAdapter : IPaymentProcessor
{
    private readonly PayPalApi _api = new();
    public void Pay(decimal amount, string currency) =>
        _api.MakePayment(currency, amount);
}

public static class AdapterDemo
{
    public static void Run()
    {
        // The client only ever sees IPaymentProcessor.
        IPaymentProcessor[] processors =
        {
            new StripeAdapter(),
            new PayPalAdapter(),
        };

        foreach (var p in processors)
        {
            p.Pay(49.99m, "USD");
        }

        Console.WriteLine();
        Console.WriteLine("Two third-party APIs, neither matched our interface.");
        Console.WriteLine("Adapters translated each one into IPaymentProcessor.");
    }
}

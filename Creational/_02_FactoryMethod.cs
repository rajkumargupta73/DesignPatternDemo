// =====================================================================
// FACTORY METHOD  (Creational)
//
// Intent:   Define an interface for creating an object, but let subclasses
//           decide which class to instantiate.
// Analogy:  A vehicle factory chain. CarFactory builds Cars, TruckFactory
//           builds Trucks. The CALLER doesn't say "new Car()" - it asks a
//           factory for "a vehicle" and gets whatever that factory makes.
// =====================================================================

namespace DesignPatterns.Creational.FactoryMethod;

// 1. The product interface
public interface INotification
{
    void Send(string to, string message);
}

// 2. Concrete products
public class EmailNotification : INotification
{
    public void Send(string to, string msg) =>
        Console.WriteLine($"  EMAIL to {to}: {msg}");
}
public class SmsNotification : INotification
{
    public void Send(string to, string msg) =>
        Console.WriteLine($"  SMS   to {to}: {msg}");
}
public class PushNotification : INotification
{
    public void Send(string to, string msg) =>
        Console.WriteLine($"  PUSH  to {to}: {msg}");
}

// 3. Creator with the FACTORY METHOD
public abstract class NotificationFactory
{
    // The factory method - subclasses override.
    public abstract INotification Create();

    // Template that uses the factory method polymorphically.
    public void Notify(string to, string msg) => Create().Send(to, msg);
}

// 4. Concrete creators
public class EmailFactory : NotificationFactory
{
    public override INotification Create() => new EmailNotification();
}
public class SmsFactory : NotificationFactory
{
    public override INotification Create() => new SmsNotification();
}
public class PushFactory : NotificationFactory
{
    public override INotification Create() => new PushNotification();
}

public static class FactoryMethodDemo
{
    public static void Run()
    {
        // Imagine this came from user preferences or config:
        var channels = new[] { "email", "sms", "push" };
        foreach (var ch in channels)
        {
            NotificationFactory factory = ch switch
            {
                "sms"   => new SmsFactory(),
                "push"  => new PushFactory(),
                _       => new EmailFactory(),
            };
            factory.Notify("alice@example.com", $"Hello via {ch.ToUpper()}!");
        }
        Console.WriteLine();
        Console.WriteLine("To add a new channel (e.g., WhatsApp):");
        Console.WriteLine("  1. Add WhatsAppNotification : INotification");
        Console.WriteLine("  2. Add WhatsAppFactory : NotificationFactory");
        Console.WriteLine("  3. Only the `switch` above changes - the rest is closed.");
    }
}

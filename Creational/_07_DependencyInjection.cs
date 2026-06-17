// =====================================================================
// DEPENDENCY INJECTION  (Creational - modern alternative)
//
// Intent:   A class declares what it needs (in its constructor) and an
//           external container hands them in. No more `new` everywhere.
// Analogy:  Restaurant. You sit at the table and the waiter brings what
//           you ordered. You don't go to the kitchen yourself.
// =====================================================================

using Microsoft.Extensions.DependencyInjection;

namespace DesignPatterns.Creational.DependencyInjection;

// Abstraction
public interface IAppLogger
{
    void Log(string msg);
}

// One implementation (we'll register this one)
public class ConsoleLogger : IAppLogger
{
    public void Log(string msg) =>
        Console.WriteLine($"  [console] {msg}");
}

// Another implementation - same interface, different behaviour
public class TimestampLogger : IAppLogger
{
    public void Log(string msg) =>
        Console.WriteLine($"  [{DateTime.Now:HH:mm:ss}] {msg}");
}

// Abstraction
public interface IEmailSender
{
    void Send(string to, string body);
}

public class SmtpEmailSender : IEmailSender
{
    private readonly IAppLogger _log;
    public SmtpEmailSender(IAppLogger log) => _log = log;
    public void Send(string to, string body)
    {
        _log.Log($"SMTP -> {to}: {body}");
    }
}

// The HIGH-LEVEL class - it declares its dependencies in the constructor.
// No `new` anywhere; the container fills these in.
public class OrderService
{
    private readonly IAppLogger _log;
    private readonly IEmailSender _email;

    public OrderService(IAppLogger log, IEmailSender email)
    {
        _log   = log;
        _email = email;
    }

    public void PlaceOrder(string customerEmail)
    {
        _log.Log($"Placing order for {customerEmail}");
        _email.Send(customerEmail, "Thank you for your order!");
        _log.Log("Order complete");
    }
}

public static class DependencyInjectionDemo
{
    public static void Run()
    {
        // Wire up the container (this would normally be in Program.cs)
        var services = new ServiceCollection();
        services.AddSingleton<IAppLogger, TimestampLogger>();    // ONE for the app
        services.AddScoped<IEmailSender, SmtpEmailSender>();     // ONE per request
        services.AddTransient<OrderService>();                   // NEW every time

        using var provider = services.BuildServiceProvider();

        // Ask the container for OrderService - it builds everything for us.
        var svc = provider.GetRequiredService<OrderService>();
        svc.PlaceOrder("alice@example.com");

        Console.WriteLine();
        Console.WriteLine("To swap logger implementations, change ONE line:");
        Console.WriteLine("    AddSingleton<IAppLogger, TimestampLogger>()");
        Console.WriteLine(" -> AddSingleton<IAppLogger, ConsoleLogger>()");
        Console.WriteLine("OrderService doesn't change. Easy to mock for tests too.");
    }
}

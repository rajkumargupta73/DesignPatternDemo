// =====================================================================
// DECORATOR  (Structural)
//
// Intent:   Add behaviour to an object DYNAMICALLY by wrapping it.
// Analogy:  Toppings on ice cream. Same scoop, layer chocolate sauce,
//           then sprinkles, then a cherry. Each layer stacks independently.
// =====================================================================

namespace DesignPatterns.Structural.Decorator;

// Common interface - real object AND decorators all implement it.
public interface INotifier
{
    void Send(string message);
}

// The base "real" notifier - does the actual work.
public class EmailNotifier : INotifier
{
    public void Send(string m) => Console.WriteLine($"  EMAIL: {m}");
}

// Decorator base - wraps another INotifier.
public abstract class NotifierDecorator : INotifier
{
    protected readonly INotifier _wrapped;
    protected NotifierDecorator(INotifier wrapped) => _wrapped = wrapped;
    public virtual void Send(string m) => _wrapped.Send(m);
}

// Concrete decorators - each adds ONE behaviour.
public class SlackDecorator : NotifierDecorator
{
    public SlackDecorator(INotifier inner) : base(inner) { }
    public override void Send(string m)
    {
        _wrapped.Send(m);                       // do the original first
        Console.WriteLine($"  SLACK: {m}");     // plus our addition
    }
}
public class SmsDecorator : NotifierDecorator
{
    public SmsDecorator(INotifier inner) : base(inner) { }
    public override void Send(string m)
    {
        _wrapped.Send(m);
        Console.WriteLine($"  SMS:   {m}");
    }
}
public class TimestampDecorator : NotifierDecorator
{
    public TimestampDecorator(INotifier inner) : base(inner) { }
    public override void Send(string m) =>
        _wrapped.Send($"[{DateTime.Now:HH:mm:ss}] {m}");
}

public static class DecoratorDemo
{
    public static void Run()
    {
        Console.WriteLine("1) Just email:");
        INotifier n1 = new EmailNotifier();
        n1.Send("Server down!");

        Console.WriteLine();
        Console.WriteLine("2) Email + Slack:");
        INotifier n2 = new SlackDecorator(new EmailNotifier());
        n2.Send("Server down!");

        Console.WriteLine();
        Console.WriteLine("3) Email + Slack + SMS, all timestamped:");
        INotifier n3 = new TimestampDecorator(
                          new SmsDecorator(
                            new SlackDecorator(
                              new EmailNotifier())));
        n3.Send("Server down!");

        Console.WriteLine();
        Console.WriteLine("Decorators stack. Same INotifier interface throughout.");
        Console.WriteLine("ASP.NET Core middleware uses exactly this pattern over HTTP.");
    }
}

// =====================================================================
// CHAIN OF RESPONSIBILITY  (Behavioural)
//
// Intent:   Pass a request along a chain of handlers until one handles it.
// Analogy:  Customer-support escalation. L1 -> L2 -> Manager.
// =====================================================================

namespace DesignPatterns.Behavioural.ChainOfResponsibility;

public class SupportTicket
{
    public string Issue { get; }
    public int    Severity { get; }
    public SupportTicket(string issue, int severity)
    { Issue = issue; Severity = severity; }
}

public abstract class SupportHandler
{
    private SupportHandler? _next;
    public SupportHandler SetNext(SupportHandler next) { _next = next; return next; }

    public void Handle(SupportTicket t)
    {
        if (CanHandle(t)) Process(t);
        else if (_next is not null) _next.Handle(t);
        else Console.WriteLine($"  !! Nobody could handle: {t.Issue}");
    }

    protected abstract bool CanHandle(SupportTicket t);
    protected abstract void Process(SupportTicket t);
}

public class Level1 : SupportHandler
{
    protected override bool CanHandle(SupportTicket t) => t.Severity <= 2;
    protected override void Process(SupportTicket t) =>
        Console.WriteLine($"  L1 fixed:      {t.Issue}");
}
public class Level2 : SupportHandler
{
    protected override bool CanHandle(SupportTicket t) => t.Severity <= 4;
    protected override void Process(SupportTicket t) =>
        Console.WriteLine($"  L2 fixed:      {t.Issue}");
}
public class Manager : SupportHandler
{
    protected override bool CanHandle(SupportTicket t) => t.Severity <= 5;
    protected override void Process(SupportTicket t) =>
        Console.WriteLine($"  Manager called for: {t.Issue}");
}

public static class ChainOfResponsibilityDemo
{
    public static void Run()
    {
        // Build the chain - L1 -> L2 -> Manager
        var l1 = new Level1();
        l1.SetNext(new Level2()).SetNext(new Manager());

        var tickets = new[]
        {
            new SupportTicket("Password reset",         severity: 1),
            new SupportTicket("Can't access reports",    severity: 3),
            new SupportTicket("Server fire!",            severity: 5),
            new SupportTicket("Pricing strategy advice", severity: 7),  // beyond chain
        };

        foreach (var t in tickets)
        {
            Console.WriteLine($"Submitting (sev {t.Severity}): {t.Issue}");
            l1.Handle(t);
        }

        Console.WriteLine();
        Console.WriteLine("ASP.NET Core middleware is this pattern applied to HTTP.");
    }
}

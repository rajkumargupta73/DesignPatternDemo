// =====================================================================
// SINGLETON  (Creational)
//
// Intent:   Ensure a class has only ONE instance and provide a global
//           access point to it.
// Analogy:  The President of a country - exactly one at a time, with a
//           well-known way to refer to "the President".
// =====================================================================

namespace DesignPatterns.Creational.Singleton;

/// <summary>
/// Thread-safe Singleton using Lazy&lt;T&gt; - the modern idiomatic C# way.
/// 'sealed' prevents subclassing the singleton (which could leak instances).
/// </summary>
public sealed class Logger
{
    // 1. Lazy<T> handles thread-safety AND one-time creation.
    private static readonly Lazy<Logger> _instance =
        new Lazy<Logger>(() => new Logger());

    // 2. The global access point.
    public static Logger Instance => _instance.Value;

    // 3. Private constructor blocks `new Logger()` from outside.
    private Logger()
    {
        Console.WriteLine("[Logger] constructed (you only see this ONCE)");
    }

    public void Log(string msg) =>
        Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] {msg}");
}

public static class SingletonDemo
{
    public static void Run()
    {
        Logger.Instance.Log("App starting...");
        Logger.Instance.Log("User logged in");
        Logger.Instance.Log("Order placed");

        // Confirm both references point to the same instance:
        var a = Logger.Instance;
        var b = Logger.Instance;
        Console.WriteLine();
        Console.WriteLine($"Same instance? {object.ReferenceEquals(a, b)}");
    }
}

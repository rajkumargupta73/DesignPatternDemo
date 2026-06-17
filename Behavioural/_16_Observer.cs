// =====================================================================
// OBSERVER  (Behavioural)
//
// Intent:   One-to-many dependency: when one object's state changes, all
//           its dependents are NOTIFIED automatically.
// Analogy:  YouTube subscriptions. Upload a video, every subscriber gets
//           a notification. You don't loop over subscribers - YouTube does.
//
// In C#, the `event` keyword IS Observer with language support.
// =====================================================================

namespace DesignPatterns.Behavioural.Observer;

// SUBJECT - publishes events
public class StockTicker
{
    public event Action<string, decimal>? PriceChanged;

    public void Update(string symbol, decimal price)
    {
        Console.WriteLine($"  [ticker] {symbol} -> {price:C}");
        PriceChanged?.Invoke(symbol, price);
    }
}

// OBSERVERS - just subscribe to the event
public class EmailAlerter
{
    public void Subscribe(StockTicker t)
    {
        t.PriceChanged += (sym, p) =>
        {
            if (p > 1000m)
                Console.WriteLine($"    EMAIL: {sym} crossed $1000!");
        };
    }
}

public class Dashboard
{
    public void Subscribe(StockTicker t)
    {
        t.PriceChanged += (sym, p) =>
            Console.WriteLine($"    DASHBOARD: refresh {sym} -> {p:C}");
    }
}

public class FileLogger
{
    public void Subscribe(StockTicker t)
    {
        t.PriceChanged += (sym, p) =>
            Console.WriteLine($"    LOG-FILE: '{sym},{p}' written");
    }
}

public static class ObserverDemo
{
    public static void Run()
    {
        var ticker = new StockTicker();

        // Three different observers subscribe - none of them know about each other.
        new EmailAlerter().Subscribe(ticker);
        new Dashboard()   .Subscribe(ticker);
        new FileLogger()  .Subscribe(ticker);

        ticker.Update("AAPL", 950m);
        ticker.Update("AAPL", 1050m);
        ticker.Update("GOOG", 2700m);

        Console.WriteLine();
        Console.WriteLine("Adding a 4th observer? Just subscribe another lambda.");
        Console.WriteLine("Removing one? `t.PriceChanged -= handler`. Loose coupling FTW.");
    }
}

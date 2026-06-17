// =====================================================================
// PROXY  (Structural)
//
// Intent:   Provide a placeholder/surrogate for another object to control
//           access (lazy load, secure, cache, log, or make remote).
// Analogy:  A credit card stands in for your bank account. Same "spend
//           money" interface, but the card checks balance, ID, and limits.
// =====================================================================

namespace DesignPatterns.Structural.Proxy;

public interface IImage
{
    void Display();
}

// The REAL object - heavy to construct.
public class HighResImage : IImage
{
    private readonly string _path;
    public HighResImage(string path)
    {
        _path = path;
        Console.WriteLine($"  + Loading {path} from disk (slow)...");
        Thread.Sleep(150);   // simulate I/O
    }
    public void Display() => Console.WriteLine($"    Showing {_path}");
}

// THE PROXY - same interface, defers the heavy work.
public class LazyImageProxy : IImage
{
    private readonly string _path;
    private HighResImage? _real;

    public LazyImageProxy(string path) { _path = path; }

    public void Display()
    {
        _real ??= new HighResImage(_path);   // load only on FIRST display
        _real.Display();
    }
}

public static class ProxyDemo
{
    public static void Run()
    {
        Console.WriteLine("Creating 5 lazy proxies (nothing loads yet)...");
        var images = new List<IImage>
        {
            new LazyImageProxy("photo1.jpg"),
            new LazyImageProxy("photo2.jpg"),
            new LazyImageProxy("photo3.jpg"),
            new LazyImageProxy("photo4.jpg"),
            new LazyImageProxy("photo5.jpg"),
        };
        Console.WriteLine("(no loads yet)");

        Console.WriteLine();
        Console.WriteLine("Display only image[0] and image[2]:");
        images[0].Display();   // loads
        images[2].Display();   // loads
        images[0].Display();   // already loaded - no slow open

        Console.WriteLine();
        Console.WriteLine("photos 1, 3, 4 never loaded - saved time + memory.");
    }
}

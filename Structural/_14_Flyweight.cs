// =====================================================================
// FLYWEIGHT  (Structural)
//
// Intent:   Support large numbers of fine-grained objects efficiently by
//           SHARING the heavy intrinsic state.
// Analogy:  Letter 'A' in a 1000-page novel. Millions of 'A's, but they
//           all share the same Font/Glyph data. Only position varies.
// =====================================================================

namespace DesignPatterns.Structural.Flyweight;

// INTRINSIC state - shared across many instances (the heavy stuff)
public class TreeType
{
    public string Name    { get; }
    public string Texture { get; }
    public TreeType(string name, string texture)
    {
        Name = name; Texture = texture;
        Console.WriteLine($"  [LOAD] heavy texture '{texture}' for '{name}' (slow!)");
    }
    public void Draw(int x, int y) =>
        Console.WriteLine($"    {Name} at ({x,4},{y,4})");
}

// FACTORY - returns the shared flyweight, creates on first request only.
public static class TreeTypeFactory
{
    private static readonly Dictionary<string, TreeType> _cache = new();
    public static TreeType Get(string name, string texture)
    {
        if (!_cache.TryGetValue(name, out var type))
        {
            type = new TreeType(name, texture);
            _cache[name] = type;
        }
        return type;
    }
    public static int CacheSize => _cache.Count;
}

// EXTRINSIC state - unique per instance (tiny: just position).
public class Tree
{
    public int X { get; }
    public int Y { get; }
    public TreeType Type { get; }
    public Tree(int x, int y, TreeType t) { X = x; Y = y; Type = t; }
    public void Draw() => Type.Draw(X, Y);
}

public static class FlyweightDemo
{
    public static void Run()
    {
        Console.WriteLine("Planting 1000 trees of 3 species...");

        var forest = new List<Tree>();
        var rnd = new Random(42);
        for (int i = 0; i < 1000; i++)
        {
            string species = (i % 3) switch
            {
                0 => "Oak",
                1 => "Pine",
                _ => "Birch",
            };
            var type = TreeTypeFactory.Get(species, $"{species.ToLower()}.png");
            forest.Add(new Tree(rnd.Next(1000), rnd.Next(1000), type));
        }

        Console.WriteLine();
        Console.WriteLine($"Total Tree instances: {forest.Count}");
        Console.WriteLine($"Total TreeType instances (the heavy assets): {TreeTypeFactory.CacheSize}");
        Console.WriteLine();
        Console.WriteLine("Drawing the first 5 trees of the forest:");
        foreach (var t in forest.Take(5)) t.Draw();

        Console.WriteLine();
        Console.WriteLine("Notice: 'LOAD heavy texture' printed only 3 times.");
        Console.WriteLine("1000 trees share 3 cached TreeType instances - huge memory win.");
    }
}

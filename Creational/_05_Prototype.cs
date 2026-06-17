// =====================================================================
// PROTOTYPE  (Creational)
//
// Intent:   Create new objects by COPYING an existing one, instead of
//           building from scratch.
// Analogy:  Photocopier or cell division - clone the original, then tweak.
// =====================================================================

namespace DesignPatterns.Creational.Prototype;

public class GameEnemy : ICloneable
{
    public string Type    { get; set; } = "";
    public int    Health  { get; set; }
    public int    Damage  { get; set; }
    public List<string> Abilities { get; set; } = new();

    // Shallow clone via MemberwiseClone, then DEEP-clone the list so two
    // clones don't share the same Abilities collection.
    public object Clone()
    {
        var copy = (GameEnemy)MemberwiseClone();
        copy.Abilities = new List<string>(Abilities);
        return copy;
    }

    public override string ToString() =>
        $"{Type} (HP {Health}, DMG {Damage}, [{string.Join(",", Abilities)}])";
}

public static class PrototypeDemo
{
    public static void Run()
    {
        // The template - all the heavy setup happens ONCE.
        var orc = new GameEnemy
        {
            Type   = "Orc",
            Health = 100,
            Damage = 15,
            Abilities = { "Charge", "Roar" }
        };

        // Spawn 5 clones quickly.
        var horde = Enumerable.Range(0, 5)
            .Select(_ => (GameEnemy)orc.Clone())
            .ToList();

        // Tweak one - the others are unaffected.
        horde[0].Type    = "Boss Orc";
        horde[0].Health  = 500;
        horde[0].Abilities.Add("Earthquake");

        Console.WriteLine("Original template:");
        Console.WriteLine("  " + orc);

        Console.WriteLine();
        Console.WriteLine("Cloned horde:");
        for (int i = 0; i < horde.Count; i++)
            Console.WriteLine($"  [{i}] {horde[i]}");

        Console.WriteLine();
        Console.WriteLine("Modern C#: `record` types give you `with` for free.");
        var goblinTemplate = new EnemyTemplate("Goblin", 30, 5);
        var goblinBoss     = goblinTemplate with { Health = 300 };
        Console.WriteLine($"  Template:   {goblinTemplate}");
        Console.WriteLine($"  with clone: {goblinBoss}");
    }
}

// Bonus: record type version of the same idea. `with` works on records.
public record EnemyTemplate(string Type, int Health, int Damage)
{
    public override string ToString() =>
        $"{Type} (HP {Health}, DMG {Damage})";
}

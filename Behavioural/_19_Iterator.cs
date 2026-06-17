// =====================================================================
// ITERATOR  (Behavioural)
//
// Intent:   Access elements of a collection sequentially without exposing
//           its underlying representation.
// Analogy:  TV channel up/down button. Don't care how channels are stored.
//
// C# gives you Iterator FOR FREE via `yield return` + IEnumerable<T>.
// =====================================================================

namespace DesignPatterns.Behavioural.Iterator;

public class FibonacciSequence : IEnumerable<long>
{
    private readonly int _count;
    public FibonacciSequence(int count) => _count = count;

    public IEnumerator<long> GetEnumerator()
    {
        long a = 0, b = 1;
        for (int i = 0; i < _count; i++)
        {
            yield return a;          // <- the magic word
            (a, b) = (b, a + b);
        }
    }

    System.Collections.IEnumerator
        System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();
}

public static class IteratorDemo
{
    public static void Run()
    {
        Console.WriteLine("First 10 Fibonacci numbers (lazy iteration):");
        foreach (var n in new FibonacciSequence(10))
            Console.Write($"  {n}");
        Console.WriteLine();

        Console.WriteLine();
        Console.WriteLine("Iterators compose with LINQ for free:");
        var evens = new FibonacciSequence(20)
            .Where(n => n % 2 == 0)
            .Take(5);

        Console.Write("First 5 EVEN Fibonacci: ");
        foreach (var n in evens) Console.Write($"  {n}");
        Console.WriteLine();

        Console.WriteLine();
        Console.WriteLine("`yield return` is lazy. The 20th Fibonacci isn't computed");
        Console.WriteLine("unless something actually asks for it.");
    }
}

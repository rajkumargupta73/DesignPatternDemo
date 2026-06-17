// =====================================================================
// OBJECT POOL  (Creational)
//
// Intent:   Reuse expensive-to-create objects instead of constantly
//           creating and destroying them.
// Analogy:  Library lending books. Don't buy a copy per reader - borrow
//           one, use it, return it. Library reuses the same books.
// =====================================================================

using System.Collections.Concurrent;

namespace DesignPatterns.Creational.ObjectPool;

// A pretend expensive resource - simulates 200ms construction cost.
public sealed class DbConnection
{
    private static int _counter;
    public  int Id { get; } = ++_counter;

    public DbConnection()
    {
        Thread.Sleep(50);   // pretend slow open()
        Console.WriteLine($"  + Opened DbConnection #{Id} (slow!)");
    }

    public void Execute(string sql) =>
        Console.WriteLine($"    [{Id}] {sql}");
}

public sealed class ConnectionPool
{
    private readonly ConcurrentQueue<DbConnection> _available = new();

    public ConnectionPool(int size)
    {
        for (int i = 0; i < size; i++)
            _available.Enqueue(new DbConnection());
    }

    public DbConnection Acquire()
    {
        if (_available.TryDequeue(out var c)) return c;
        throw new InvalidOperationException("Pool exhausted!");
    }

    public void Return(DbConnection c) => _available.Enqueue(c);

    public int Available => _available.Count;
}

/// <summary>
/// Wrapping the lease in IDisposable means `using` returns the connection
/// to the pool automatically, even on exception.
/// </summary>
public sealed class PooledConnection : IDisposable
{
    private readonly ConnectionPool _pool;
    public DbConnection Conn { get; }

    public PooledConnection(ConnectionPool pool)
    {
        _pool = pool;
        Conn  = pool.Acquire();
    }
    public void Dispose() => _pool.Return(Conn);
}

public static class ObjectPoolDemo
{
    public static void Run()
    {
        Console.WriteLine("Creating a pool of 3 connections (slow openings happen NOW)...");
        var pool = new ConnectionPool(size: 3);
        Console.WriteLine($"Available after fill: {pool.Available}");

        Console.WriteLine();
        Console.WriteLine("Running 6 queries against a pool of 3 - reuse only.");
        for (int i = 0; i < 6; i++)
        {
            using var lease = new PooledConnection(pool);   // <- auto-return
            lease.Conn.Execute($"SELECT * FROM Orders WHERE Id={i}");
        }

        Console.WriteLine();
        Console.WriteLine($"Available at end:  {pool.Available} (all 3 returned)");
        Console.WriteLine("Notice: only 3 connections opened (top of demo) - then reused.");
    }
}

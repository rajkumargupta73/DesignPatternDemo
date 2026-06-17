// =====================================================================
// MEDIATOR  (Behavioural)
//
// Intent:   Define an object that encapsulates how a set of objects
//           INTERACT, preventing them from referring to each other directly.
// Analogy:  Air traffic control. Planes talk to the tower, not each other.
// =====================================================================

namespace DesignPatterns.Behavioural.Mediator;

// Mediator interface
public interface IChatRoom
{
    void Register(User user);
    void Broadcast(string from, string message);
    void DirectMessage(string from, string to, string message);
}

// The mediator - knows every participant
public class ChatRoom : IChatRoom
{
    private readonly Dictionary<string, User> _users = new();

    public void Register(User u)
    {
        u.Room = this;
        _users[u.Name] = u;
    }

    public void Broadcast(string from, string message)
    {
        foreach (var u in _users.Values.Where(x => x.Name != from))
            u.Receive(from, message);
    }

    public void DirectMessage(string from, string to, string message)
    {
        if (_users.TryGetValue(to, out var target))
            target.Receive($"{from} (DM)", message);
        else
            Console.WriteLine($"    [room] No such user: {to}");
    }
}

// 'Colleague' class - talks only to the mediator
public class User
{
    public string Name { get; }
    public IChatRoom? Room { get; set; }
    public User(string name) { Name = name; }

    public void Send(string message) => Room?.Broadcast(Name, message);
    public void SendTo(string user, string message) =>
        Room?.DirectMessage(Name, user, message);

    public void Receive(string from, string m) =>
        Console.WriteLine($"  [{Name} sees] {from}: {m}");
}

public static class MediatorDemo
{
    public static void Run()
    {
        var room = new ChatRoom();
        var alice = new User("Alice");
        var bob   = new User("Bob");
        var carol = new User("Carol");

        room.Register(alice);
        room.Register(bob);
        room.Register(carol);

        Console.WriteLine("--- broadcast ---");
        alice.Send("Hi everyone!");
        bob.Send("Hey Alice!");

        Console.WriteLine();
        Console.WriteLine("--- direct message ---");
        carol.SendTo("Alice", "Pssst, secret news");

        Console.WriteLine();
        Console.WriteLine("Users NEVER reference each other - only the room.");
        Console.WriteLine("Add a 4th user? No edits to the existing 3.");
        Console.WriteLine("MediatR library implements this in modern .NET.");
    }
}

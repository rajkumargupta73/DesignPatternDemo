// =====================================================================
// COMMAND  (Behavioural)
//
// Intent:   Encapsulate a request as an OBJECT. Lets you queue, log,
//           parameterise, and undo requests.
// Analogy:  Restaurant order TICKET. Customer's request becomes an
//           object that gets passed around: waiter -> kitchen.
// =====================================================================

namespace DesignPatterns.Behavioural.Command;

// 1. Common command interface
public interface ICommand
{
    void Execute();
    void Undo();
}

// 2. The 'receiver' - the thing that does the real work.
public class TextDocument
{
    public string Text { get; private set; } = "";
    public void Append(string s) => Text += s;
    public void Remove(int count) =>
        Text = Text.Substring(0, Math.Max(0, Text.Length - count));
}

// 3. Concrete commands
public class TypeCommand : ICommand
{
    private readonly TextDocument _doc;
    private readonly string _what;
    public TypeCommand(TextDocument doc, string what) { _doc = doc; _what = what; }
    public void Execute() => _doc.Append(_what);
    public void Undo()    => _doc.Remove(_what.Length);
}

// 4. The INVOKER - runs commands, holds a history for undo.
public class CommandInvoker
{
    private readonly Stack<ICommand> _history = new();
    public void Run(ICommand cmd)
    {
        cmd.Execute();
        _history.Push(cmd);
    }
    public void Undo()
    {
        if (_history.TryPop(out var last)) last.Undo();
    }
}

public static class CommandDemo
{
    public static void Run()
    {
        var doc = new TextDocument();
        var inv = new CommandInvoker();

        inv.Run(new TypeCommand(doc, "Hello, "));
        inv.Run(new TypeCommand(doc, "world"));
        inv.Run(new TypeCommand(doc, "!!!"));

        Console.WriteLine($"After typing:  \"{doc.Text}\"");

        inv.Undo();
        Console.WriteLine($"After 1 undo:  \"{doc.Text}\"");
        inv.Undo();
        Console.WriteLine($"After 2 undos: \"{doc.Text}\"");
        inv.Undo();
        Console.WriteLine($"After 3 undos: \"{doc.Text}\"");

        Console.WriteLine();
        Console.WriteLine("Each ICommand could also be queued, sent over the network,");
        Console.WriteLine("scheduled, or logged - that's why this pattern is everywhere.");
    }
}

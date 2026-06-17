// =====================================================================
// MEMENTO  (Behavioural)
//
// Intent:   Capture and externalise an object's internal STATE so the
//           object can be RESTORED later - without violating encapsulation.
// Analogy:  Save file in a video game.
//
// Three roles:
//   ORIGINATOR  - the object whose state we save (TextEditor below)
//   MEMENTO     - opaque snapshot (TextMemento)
//   CARETAKER   - holds the mementos, never reads them (History)
// =====================================================================

namespace DesignPatterns.Behavioural.Memento;

// MEMENTO - opaque to the outside world.
public class TextMemento
{
    // 'internal' on a sealed assembly = only TextEditor (same assembly)
    // can read it. The caretaker can hold it but can't peek.
    internal string Snapshot { get; }
    internal TextMemento(string snapshot) => Snapshot = snapshot;
}

// ORIGINATOR - creates and restores its own mementos.
public class TextEditor
{
    private string _text = "";

    public void Type(string s)  => _text += s;
    public string Read()        => _text;

    public TextMemento Save()              => new TextMemento(_text);
    public void Restore(TextMemento m)     => _text = m.Snapshot;
}

// CARETAKER - just stores mementos.
public class History
{
    private readonly Stack<TextMemento> _stack = new();
    public void Push(TextMemento m) => _stack.Push(m);
    public TextMemento? Pop() => _stack.TryPop(out var m) ? m : null;
    public int Count => _stack.Count;
}

public static class MementoDemo
{
    public static void Run()
    {
        var editor  = new TextEditor();
        var history = new History();

        editor.Type("Hello, ");          history.Push(editor.Save());
        editor.Type("world");             history.Push(editor.Save());
        editor.Type("!");                 history.Push(editor.Save());
        editor.Type(" Extra typing that should be undone.");

        Console.WriteLine($"Current text:        \"{editor.Read()}\"");

        // Undo - pop last snapshot, restore.
        var m1 = history.Pop();
        if (m1 is not null) editor.Restore(m1);
        Console.WriteLine($"After 1st undo:      \"{editor.Read()}\"");

        var m2 = history.Pop();
        if (m2 is not null) editor.Restore(m2);
        Console.WriteLine($"After 2nd undo:      \"{editor.Read()}\"");

        var m3 = history.Pop();
        if (m3 is not null) editor.Restore(m3);
        Console.WriteLine($"After 3rd undo:      \"{editor.Read()}\"");

        Console.WriteLine();
        Console.WriteLine("History never reads the snapshot. Only TextEditor restores.");
        Console.WriteLine("Encapsulation preserved AND undo works.");
    }
}

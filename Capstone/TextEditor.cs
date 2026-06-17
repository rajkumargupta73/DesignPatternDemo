// =====================================================================
// CAPSTONE - Five patterns working together in a TextEditor.
//
//   Composite  : document is a tree of paragraphs (could nest)
//   Strategy   : pluggable IFormatter (Plain / Html / Markdown)
//   Command    : TypeCommand with Execute / Undo
//   Memento    : each TypeCommand snapshots the paragraph state
//   Observer   : StatusChanged event fires on every action
//
// None of the patterns know about each other - they only share interfaces.
// =====================================================================

namespace DesignPatterns.Capstone;

// ========================
// COMPOSITE - document tree
// ========================
public interface IDocumentNode
{
    string Render(IFormatter formatter);
}

public class Paragraph : IDocumentNode
{
    public string Text { get; set; } = "";
    public string Render(IFormatter f) => f.FormatParagraph(Text);
}

// ========================
// STRATEGY - formatter
// ========================
public interface IFormatter
{
    string FormatParagraph(string s);
}

public class PlainFormatter : IFormatter
{
    public string FormatParagraph(string s) => s;
}

public class HtmlFormatter : IFormatter
{
    public string FormatParagraph(string s) => $"<p>{s}</p>";
}

public class MarkdownFormatter : IFormatter
{
    public string FormatParagraph(string s) => $"> {s}";
}

// ========================
// COMMAND + MEMENTO - undo
// ========================
public interface ICommand
{
    void Execute();
    void Undo();
}

public class TypeCommand : ICommand
{
    private readonly Paragraph _para;
    private readonly string _add;
    private string _snapshotBefore = "";          // MEMENTO

    public TypeCommand(Paragraph p, string add) { _para = p; _add = add; }

    public void Execute()
    {
        _snapshotBefore = _para.Text;             // capture
        _para.Text += _add;
    }

    public void Undo() => _para.Text = _snapshotBefore;   // restore
}

// ========================
// OBSERVER - status events
// ========================
public class Editor
{
    public Paragraph Para { get; } = new Paragraph();
    public IFormatter Formatter { get; set; } = new PlainFormatter();
    private readonly Stack<ICommand> _history = new();
    private readonly Stack<ICommand> _redo    = new();

    public event Action<string>? StatusChanged;

    public void Type(string s)
    {
        var cmd = new TypeCommand(Para, s);
        cmd.Execute();
        _history.Push(cmd);
        _redo.Clear();
        StatusChanged?.Invoke($"Typed '{s}'  history depth = {_history.Count}");
    }

    public void Undo()
    {
        if (_history.TryPop(out var last))
        {
            last.Undo();
            _redo.Push(last);
            StatusChanged?.Invoke($"Undo                   history depth = {_history.Count}");
        }
        else StatusChanged?.Invoke("Nothing to undo");
    }

    public void Redo()
    {
        if (_redo.TryPop(out var next))
        {
            next.Execute();
            _history.Push(next);
            StatusChanged?.Invoke($"Redo                   history depth = {_history.Count}");
        }
        else StatusChanged?.Invoke("Nothing to redo");
    }

    public string Render() => Para.Render(Formatter);
}

public static class TextEditorCapstoneDemo
{
    public static void Run()
    {
        var editor = new Editor();

        // OBSERVER - subscribe two listeners
        editor.StatusChanged += s => Console.WriteLine($"  [status]  {s}");
        editor.StatusChanged += s =>
        {
            // pretend file logger
            // (in a real app we'd write to disk)
        };

        Console.WriteLine("--- Typing ---");
        editor.Type("Hello, ");          // COMMAND + MEMENTO
        editor.Type("design ");
        editor.Type("patterns!");

        Console.WriteLine();
        Console.WriteLine($"Plain    : {editor.Render()}");

        // STRATEGY swap
        editor.Formatter = new HtmlFormatter();
        Console.WriteLine($"HTML     : {editor.Render()}");

        editor.Formatter = new MarkdownFormatter();
        Console.WriteLine($"Markdown : {editor.Render()}");

        Console.WriteLine();
        Console.WriteLine("--- Undo / Redo ---");
        editor.Undo();
        editor.Undo();
        Console.WriteLine($"After 2 undos : {editor.Render()}");

        editor.Redo();
        Console.WriteLine($"After 1 redo  : {editor.Render()}");

        Console.WriteLine();
        Console.WriteLine("Five patterns at once. Each owned ONE concern:");
        Console.WriteLine("  Composite : document tree (Paragraph)");
        Console.WriteLine("  Strategy  : interchangeable IFormatter");
        Console.WriteLine("  Command   : TypeCommand records each typing action");
        Console.WriteLine("  Memento   : snapshot inside TypeCommand for undo");
        Console.WriteLine("  Observer  : StatusChanged broadcast to subscribers");
    }
}

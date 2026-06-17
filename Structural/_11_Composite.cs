// =====================================================================
// COMPOSITE  (Structural)
//
// Intent:   Compose objects into TREES and let clients treat individuals
//           and groups uniformly.
// Analogy:  File system. A folder contains files AND folders. Asking
//           "how big is this thing?" works the same on either.
// =====================================================================

namespace DesignPatterns.Structural.Composite;

// Common interface for BOTH leaf (file) and composite (folder).
public interface IFileSystemItem
{
    string Name { get; }
    long   Size { get; }
    void   Print(string indent = "");
}

// LEAF - a single file
public class FsFile : IFileSystemItem
{
    public string Name { get; }
    public long   Size { get; }
    public FsFile(string name, long size) { Name = name; Size = size; }
    public void Print(string indent = "") =>
        Console.WriteLine($"{indent}- {Name}  ({Size} bytes)");
}

// COMPOSITE - a folder that contains other items (files OR folders)
public class Folder : IFileSystemItem
{
    public string Name { get; }
    private readonly List<IFileSystemItem> _children = new();

    public Folder(string name) { Name = name; }
    public Folder Add(IFileSystemItem item) { _children.Add(item); return this; }

    // Polymorphic recursion - sums children's sizes whatever they are.
    public long Size => _children.Sum(c => c.Size);

    public void Print(string indent = "")
    {
        Console.WriteLine($"{indent}+ {Name}/  ({Size} bytes total)");
        foreach (var c in _children) c.Print(indent + "  ");
    }
}

public static class CompositeDemo
{
    public static void Run()
    {
        var root = new Folder("project")
            .Add(new FsFile("README.md", 200))
            .Add(new Folder("src")
                .Add(new FsFile("Program.cs", 1500))
                .Add(new FsFile("Helper.cs",   800)))
            .Add(new Folder("docs")
                .Add(new FsFile("manual.pdf", 50_000))
                .Add(new Folder("images")
                    .Add(new FsFile("logo.png", 12_000))
                    .Add(new FsFile("diagram.png", 28_000))));

        root.Print();

        Console.WriteLine();
        Console.WriteLine($"Total project size: {root.Size:N0} bytes");
        Console.WriteLine("Notice: Folder.Size and File.Size are called the same way.");
        Console.WriteLine("The TREE handles recursion - the client doesn't.");
    }
}

# Design Patterns — All Demos in One .NET 8 Project

A single console application containing every design pattern demo from the 5-session course. Students can run any one with a menu pick or a command-line argument.

## Stack

- **.NET 8** (`net8.0`)
- C# 12
- Single NuGet package: `Microsoft.Extensions.DependencyInjection` (used only by the DI demo)

## Open in Visual Studio / Rider

Double-click **`DesignPatterns_AllDemos.sln`** to open the solution. The .sln contains a single project (`DesignPatterns_AllDemos.csproj`) targeting `net8.0`.

## Run it from the CLI

```
dotnet run
```

Or build via the solution (what VS does behind the scenes):

```
dotnet build DesignPatterns_AllDemos.sln
dotnet run --project DesignPatterns_AllDemos.csproj
```

You'll see an interactive menu:

```
==============================================
  Design Patterns - all demos in ONE app
==============================================

--- Creational ---
   1. Singleton
   2. Factory Method
   3. Abstract Factory
   4. Builder
   5. Prototype
   6. Object Pool
   7. Dependency Injection

--- Structural ---
   8. Adapter
   9. Facade
  10. Decorator
  11. Composite
  12. Proxy
  13. Bridge
  14. Flyweight

--- Behavioural ---
  15. Strategy
  16. Observer
  17. Command
  18. State
  19. Iterator
  20. Template Method
  21. Chain of Responsibility
  22. Mediator
  23. Memento
  24. Visitor

--- Capstone ---
  25. TextEditor Capstone

  q. Quit

Pick a number (or 'q' to quit):
```

### Skip the menu

```
dotnet run -- 7              # by number
dotnet run -- singleton      # by name (partial match)
dotnet run -- decorator
dotnet run -- capstone
```

## Folder layout

```
DesignPatterns_AllDemos/
├── DesignPatterns_AllDemos.sln      (Visual Studio / Rider solution)
├── DesignPatterns_AllDemos.csproj
├── Program.cs                 (menu + dispatcher)
├── Creational/
│   ├── _01_Singleton.cs
│   ├── _02_FactoryMethod.cs
│   ├── _03_AbstractFactory.cs
│   ├── _04_Builder.cs
│   ├── _05_Prototype.cs
│   ├── _06_ObjectPool.cs
│   └── _07_DependencyInjection.cs
├── Structural/
│   ├── _08_Adapter.cs
│   ├── _09_Facade.cs
│   ├── _10_Decorator.cs
│   ├── _11_Composite.cs
│   ├── _12_Proxy.cs
│   ├── _13_Bridge.cs
│   └── _14_Flyweight.cs
├── Behavioural/
│   ├── _15_Strategy.cs
│   ├── _16_Observer.cs
│   ├── _17_Command.cs
│   ├── _18_State.cs
│   ├── _19_Iterator.cs
│   ├── _20_TemplateMethod.cs
│   ├── _21_ChainOfResponsibility.cs
│   ├── _22_Mediator.cs
│   ├── _23_Memento.cs
│   └── _24_Visitor.cs
└── Capstone/
    └── TextEditor.cs          (5 patterns combined)
```

## How each demo is wired

Every pattern file declares its own namespace (`DesignPatterns.Creational.Singleton`, `DesignPatterns.Structural.Adapter`, …) so class names can repeat without collisions. Each file exposes one `public static class XxxDemo` with a `Run()` method, called by the menu in `Program.cs`.

This means students can:
- Study one pattern in isolation by opening one file
- Run it instantly without setting up a separate project
- Compare two patterns side-by-side (e.g., Strategy vs State) by running both
- Modify one demo without breaking the rest
""")

// =====================================================================
// ABSTRACT FACTORY  (Creational)
//
// Intent:   Provide an interface for creating FAMILIES of related objects
//           without specifying their concrete classes.
// Analogy:  Furniture style. Pick "Modern" or "Victorian". The Modern
//           factory builds Modern Chair + Sofa + Table that all match.
//           You never accidentally mix a Modern chair with a Victorian sofa.
// =====================================================================

namespace DesignPatterns.Creational.AbstractFactory;

// Product family - Button + Checkbox (both per platform)
public interface IButton   { void Render(); }
public interface ICheckbox { void Render(); }

// Family A - Windows-style widgets
public class WindowsButton : IButton
{
    public void Render() => Console.WriteLine("  [Win][BTN]   <-- Windows button");
}
public class WindowsCheckbox : ICheckbox
{
    public void Render() => Console.WriteLine("  [Win][X]     <-- Windows checkbox");
}

// Family B - macOS-style widgets
public class MacButton : IButton
{
    public void Render() => Console.WriteLine("  (Mac){BTN}   <-- Mac button");
}
public class MacCheckbox : ICheckbox
{
    public void Render() => Console.WriteLine("  (Mac){o}     <-- Mac checkbox");
}

// The ABSTRACT FACTORY - one method per family member
public interface IUIFactory
{
    IButton   CreateButton();
    ICheckbox CreateCheckbox();
}

// Concrete factories - each only produces matching widgets
public class WindowsFactory : IUIFactory
{
    public IButton   CreateButton()   => new WindowsButton();
    public ICheckbox CreateCheckbox() => new WindowsCheckbox();
}
public class MacFactory : IUIFactory
{
    public IButton   CreateButton()   => new MacButton();
    public ICheckbox CreateCheckbox() => new MacCheckbox();
}

// A view that doesn't know which platform it's rendering for
public class SettingsScreen
{
    private readonly IButton   _saveButton;
    private readonly ICheckbox _rememberMe;

    public SettingsScreen(IUIFactory ui)
    {
        _saveButton = ui.CreateButton();
        _rememberMe = ui.CreateCheckbox();
    }
    public void Render()
    {
        Console.WriteLine("Settings:");
        _rememberMe.Render();
        _saveButton.Render();
    }
}

public static class AbstractFactoryDemo
{
    public static void Run()
    {
        Console.WriteLine("Rendering Settings on Windows...");
        new SettingsScreen(new WindowsFactory()).Render();

        Console.WriteLine();
        Console.WriteLine("Rendering the SAME Settings on Mac...");
        new SettingsScreen(new MacFactory()).Render();

        Console.WriteLine();
        Console.WriteLine("Note: SettingsScreen knows nothing about Windows or Mac.");
        Console.WriteLine("Pick the factory once - everything matches automatically.");
    }
}

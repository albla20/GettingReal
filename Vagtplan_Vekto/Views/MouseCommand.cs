using System.Windows;
using System.Windows.Input;

namespace Vagtplan_Vekto.Views;

public static class MouseCommand
{
    public static readonly DependencyProperty CommandProperty =
        DependencyProperty.RegisterAttached(
            "Command",
            typeof(ICommand),
            typeof(MouseCommand),
            new PropertyMetadata(null, OnCommandChanged));

    public static readonly DependencyProperty CommandParameterProperty =
        DependencyProperty.RegisterAttached(
            "CommandParameter",
            typeof(object),
            typeof(MouseCommand),
            new PropertyMetadata(null));

    public static ICommand? GetCommand(DependencyObject dependencyObject)
    {
        return (ICommand?)dependencyObject.GetValue(CommandProperty);
    }

    public static void SetCommand(
        DependencyObject dependencyObject,
        ICommand? value)
    {
        dependencyObject.SetValue(CommandProperty, value);
    }

    public static object? GetCommandParameter(DependencyObject dependencyObject)
    {
        return dependencyObject.GetValue(CommandParameterProperty);
    }

    public static void SetCommandParameter(
        DependencyObject dependencyObject,
        object? value)
    {
        dependencyObject.SetValue(CommandParameterProperty, value);
    }

    private static void OnCommandChanged(
        DependencyObject dependencyObject,
        DependencyPropertyChangedEventArgs e)
    {
        if (dependencyObject is not UIElement element)
        {
            return;
        }

        element.MouseLeftButtonUp -= Element_MouseLeftButtonUp;

        if (e.NewValue is ICommand)
        {
            element.MouseLeftButtonUp += Element_MouseLeftButtonUp;
        }
    }

    private static void Element_MouseLeftButtonUp(
        object sender,
        MouseButtonEventArgs e)
    {
        if (e.Handled || sender is not DependencyObject dependencyObject)
        {
            return;
        }

        ICommand? command = GetCommand(dependencyObject);
        object? parameter = GetCommandParameter(dependencyObject);

        if (command?.CanExecute(parameter) != true)
        {
            return;
        }

        command.Execute(parameter);
        e.Handled = true;
    }
}

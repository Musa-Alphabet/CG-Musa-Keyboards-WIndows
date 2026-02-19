using Avalonia.Controls;
using Avalonia;
using System.Windows.Input;
using System;
using Avalonia.Data;


namespace Musa.Utilities;

public class LayoutUpdatedCommandBehavior : AvaloniaObject
{
    public static readonly AttachedProperty<ICommand> CommandProperty =
        AvaloniaProperty.RegisterAttached<LayoutUpdatedCommandBehavior, Control, ICommand>("Command", null, false, BindingMode.OneTime);

    public static ICommand GetCommand(Control control)
    {
        return control.GetValue(CommandProperty);
    }

    public static void SetCommand(Control control, ICommand value)
    {
        control.SetValue(CommandProperty, value);
    }

    static LayoutUpdatedCommandBehavior()
    {
        CommandProperty.Changed.Subscribe(e =>
        {
            if (e.NewValue.Value != null && e.Sender is Window window)
            {
                EventHandler layoutUpdatedHandler = (sender, args) =>
                {
                    var command = GetCommand((Control)sender);
                    if (command.CanExecute(null))
                    {
                        command.Execute(null);
                    }
                };

                EventHandler contextChangedHandler = null;

                contextChangedHandler = (sender, args) =>
                {
                    window.DataContextChanged -= contextChangedHandler;
                    window.LayoutUpdated -= layoutUpdatedHandler;

                    var command = GetCommand((Control)sender);
                    if (command.CanExecute(null))
                    {
                        command.Execute(null);
                    }
                };

                window.DataContextChanged += contextChangedHandler;
                window.LayoutUpdated += layoutUpdatedHandler;
            }
        });
    }
}
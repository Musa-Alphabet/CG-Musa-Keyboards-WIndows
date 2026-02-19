using Avalonia.Controls;
using Avalonia;

namespace Musa.Utilities;

public class SizeObserver
{
    public static readonly AttachedProperty<double> ObservedHeightProperty =
        AvaloniaProperty.RegisterAttached<SizeObserver, Control, double>("ObservedHeight");

    public static double GetObservedHeight(Control element)
    {
        return element.GetValue(ObservedHeightProperty);
    }

    public static void SetHt(Control element, double value)
    {
        element.SetValue(ObservedHeightProperty, value);
    }

    static SizeObserver()
    {
        Control.BoundsProperty.Changed.AddClassHandler<Button>((ctl, args) =>
        {
            if (ctl.Tag is not (int and 0))
            {
                return;
            }

            if (args.NewValue is Rect b)
            {
                SetHt(ctl, b.Height);
            }
        });

        Control.BoundsProperty.Changed.AddClassHandler<ItemsControl>((ctl, args) =>
        {
            if (args.NewValue is Rect b)
            {
                SetHt(ctl, b.Height);
            }
        });
    }
}
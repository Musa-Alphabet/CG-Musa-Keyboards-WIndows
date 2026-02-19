using Avalonia.Controls;
using Avalonia;
using System;
using Avalonia.Data;
using System.Reactive.Linq;

namespace Musa.Utilities;

public class GridHelpers
{
    public static readonly AttachedProperty<RowDefinitions> RdfsProperty =
        AvaloniaProperty.RegisterAttached<GridHelpers, Grid, RowDefinitions>("Rdfs", null, false, BindingMode.OneWay);

    public static readonly AttachedProperty<ColumnDefinitions> CdfsProperty =
        AvaloniaProperty.RegisterAttached<GridHelpers, Grid, ColumnDefinitions>("Cdfs", null, false, BindingMode.OneWay);

    public static void SetRdfs(Grid element, ColumnDefinitions value) =>
        element.SetValue(RdfsProperty, value);

    public static RowDefinitions? GetRdfs(Grid element) =>
        (RowDefinitions?)element.GetValue(RdfsProperty);

    public static void SetCdfs(Grid element, ColumnDefinitions value) =>
        element.SetValue(CdfsProperty, value);

    public static ColumnDefinitions? GetCdfs(Grid element) =>
        (ColumnDefinitions?)element.GetValue(CdfsProperty);


    static GridHelpers()
    {
        RdfsProperty.Changed.Subscribe(OnRdfs);
        CdfsProperty.Changed.Subscribe(OnCdfs);
        RowProperty.Changed.Subscribe(OnGr);
        ColumnProperty.Changed.Subscribe(OnCl);
        
    }

    private static void OnRdfs(AvaloniaPropertyChangedEventArgs<RowDefinitions> e)
    {
        if (e.Sender is Grid grid)
        {
            var value = e.NewValue.GetValueOrDefault();
            if (value != null)
            {
                grid.RowDefinitions.Clear();
                grid.RowDefinitions.AddRange(value);
            }
        }
    }

    private static void OnCdfs(AvaloniaPropertyChangedEventArgs<ColumnDefinitions> e)
    {

        if (e.Sender is Grid grid)
        {
            var value = e.NewValue.GetValueOrDefault();
            if (value != null)
            {
                grid.ColumnDefinitions.Clear();
                grid.ColumnDefinitions.AddRange(value);
            }
        }
    }


    public static readonly AttachedProperty<int> RowProperty =
        AvaloniaProperty.RegisterAttached<GridHelpers, Control, int>("Row", 1, false, BindingMode.TwoWay);

    public static readonly AttachedProperty<int> ColumnProperty =
        AvaloniaProperty.RegisterAttached<GridHelpers, Control, int>("Column", 1, false, BindingMode.TwoWay);

    public static void SetRow(Button element, int value) =>
        element.SetValue(RowProperty, value);

    public static int GetRow(Button element) =>
        element.GetValue(RowProperty);

    public static void SetColumn(Button element, int value) =>
        element.SetValue(ColumnProperty, value);

    public static int GetColumn(Button element) =>
        element.GetValue(ColumnProperty);

    private static void OnGr(AvaloniaPropertyChangedEventArgs<int> e)
    {
        if (e.Sender is Control control && e.NewValue.HasValue)
        {
            var value = e.NewValue.Value;
            Grid.SetRow(control, value);
        }
    }


    private static void OnCl(AvaloniaPropertyChangedEventArgs<int> e)
    {
        if (e.Sender is Control control && e.NewValue.HasValue)
        {
            var value = e.NewValue.Value;
            Grid.SetColumn(control, value);
        }
    }
}
using Avalonia.Data.Converters;
using Avalonia.Markup.Xaml.Templates;
using System.Globalization;
using System;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Musa.Core;

namespace Musa.Converters;

public class ButtonContentTemplateConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if(value == null)
        {
            return null;
        }

        var lifetime = (Application.Current.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime);
        var window = lifetime.MainWindow;
        var btTxt = (value as MusaCharMetadata).DisText;
        var template = (DataTemplate)window.Resources[btTxt == " " ? "SpaceKeyTemplate" : "DefaultKeyTemplate"];

        return template;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

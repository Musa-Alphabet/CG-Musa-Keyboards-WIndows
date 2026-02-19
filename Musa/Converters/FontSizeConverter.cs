using Avalonia.Data.Converters;
using System.Globalization;
using System;
using Avalonia.Data;
using System.Collections.Generic;

namespace Musa.Converters;

public class FontSizeConverter : IMultiValueConverter
{
    public object Convert(IList<object> values, Type targetType, object parameter, CultureInfo culture)
    {
        if (values[0] is double fontSize && values[1] is double modifier)
        {
            return fontSize * modifier;
        }

        return BindingOperations.DoNothing;
    }
}
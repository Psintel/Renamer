using System;
using System.Collections.Generic;
using System.Globalization;
using Avalonia;
using Avalonia.Data.Converters;
using Renamer.App.Models;

namespace Renamer.App.Services;

public sealed class SortArrowConverter : IValueConverter, IMultiValueConverter
{
    public static SortArrowConverter Instance { get; } = new();

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not SortState state)
            return string.Empty;

        return Arrow(state, parameter as string);
    }

    public object? Convert(IList<object?> values, Type targetType, object? parameter, CultureInfo culture)
    {
        if (values.Count < 1 || values[0] is not SortState state)
            return string.Empty;

        var column = parameter as string ?? (values.Count > 1 ? values[1] as string : null);

        return Arrow(state, column);
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return AvaloniaProperty.UnsetValue;
    }

    private static string Arrow(SortState state, string? column)
    {
        if (column is null || !string.Equals(state.Column, column, StringComparison.Ordinal))
            return string.Empty;
        
        return state.Descending ? "\u25BC" : "\u25B2";
    }
}

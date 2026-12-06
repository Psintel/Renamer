using System;
using System.Globalization;
using Avalonia.Data.Converters;
using System.Collections.Generic;
using Renamer.App.Models;


namespace Renamer.App.Services;

public sealed class SortArrowConverter : IMultiValueConverter
{
    public static SortArrowConverter Instance { get; } = new();

    public object? Convert(IList<object?> values, Type targetType, object? parameter, CultureInfo culture)
    {
        if (values.Count < 2 || values[0] is not SortState state || values[1] is not string column)
            return string.Empty;

        return state.Column == column
            ? (state.Descending ? "▼" : "▲")
            : string.Empty;
    }
}
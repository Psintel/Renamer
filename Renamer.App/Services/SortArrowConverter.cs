using System;
using System.Globalization;
using Avalonia.Data.Converters;

namespace Renamer.App.Services;

public sealed class SortArrowConverter : IValueConverter
{
    public static SortArrowConverter Instance { get; } = new();

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not string state || parameter is not string column)
        {
            return string.Empty;
        }

        var parts = state.Split(':');
        return parts.Length == 2 && parts[0] == column
            ? (parts[1] == "True" ? "▼" : "▲")
            : string.Empty;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
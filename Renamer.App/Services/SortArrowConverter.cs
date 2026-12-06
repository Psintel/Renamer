using System;
using System.Collections.Generic;
using System.Globalization;
using Avalonia;
using Avalonia.Data.Converters;
using Renamer.App.Models;

namespace Renamer.App.Services;

/// <summary>
/// Shows the direction of the sorting: an arrow for the column the list is sorted by and
/// nothing for the other ones.
/// </summary>
/// <remarks>
/// <para>
/// The value of the binding is the <see cref="SortState"/> of the list, the key of the column
/// the arrow belongs to is the parameter of the converter.
/// </para>
/// <para>
/// The converter can also be used with a multi binding: the first value is the state of the
/// sorting, the second one is the key of the column the arrow belongs to.
/// </para>
/// </remarks>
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

        // The arrows are written as escape sequences, so the file stays independent of its encoding.
        return state.Descending ? "\u25BC" : "\u25B2";
    }
}

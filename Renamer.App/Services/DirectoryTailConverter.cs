using System;
using System.Globalization;
using Avalonia;
using Avalonia.Data.Converters;

namespace Renamer.App.Services;

/// <summary>
/// Shortens the folder of a file for the column of the table: the tail of the path carries
/// the information (the head of the path is the same for every file of the list), so only the
/// last two parts of the path stay in the column and the whole folder is in the tooltip.
/// </summary>
public sealed class DirectoryTailConverter : IValueConverter
{
    public static DirectoryTailConverter Instance { get; } = new();

    private static readonly char[] Separators = ['/', '\\'];

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not string path || path.Length == 0)
            return string.Empty;

        var last = path.LastIndexOfAny(Separators);

        if (last <= 0)
            return path;

        var previous = path.LastIndexOfAny(Separators, last - 1);

        if (previous < 0)
            return path;

        return "…" + path[previous..];
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return AvaloniaProperty.UnsetValue;
    }
}

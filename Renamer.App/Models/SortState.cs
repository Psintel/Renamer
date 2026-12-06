namespace Renamer.App.Models;

/// <summary>
/// The column the list is sorted by and the direction of the sorting.
/// </summary>
/// <param name="Column">Key of the column, null when the list is not sorted.</param>
/// <param name="Descending">True when the list is sorted from the biggest value to the smallest one.</param>
public sealed record SortState(string? Column, bool Descending);

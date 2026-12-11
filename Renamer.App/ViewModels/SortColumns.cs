namespace Renamer.App.ViewModels;

/// <summary>
/// The columns of the table of the files that can be sorted.
/// The value of a column is its title: the header of the column shows it and
/// the sort of the list compares the rows by it.
/// </summary>
public static class SortColumns
{
    public const string Name = "Name";
    public const string NewName = "New name";
    public const string Folder = "Folder";
    public const string RowStatus = "Status";
    public const string ErrorDescription = "Error";
}

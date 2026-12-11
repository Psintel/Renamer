namespace Renamer.App.Models;

public enum RowStatus
{
    Pending,
    Success,
    Skipped,
    Failed,

    // The rule was applied, but the file cannot be renamed:
    // another file of the list or a file of the disk has the same name.
    Conflict
}
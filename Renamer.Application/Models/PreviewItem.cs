namespace Renamer.Application.Models;

public class PreviewItem
{
    public string OriginalPath { get; }
    public string NewPath { get; }

    public bool IsConflict { get; internal set; }
    public bool IsError { get; internal set; }

    public PreviewItem(
        string originalPath,
        string newPath,
        bool isConflict = false,
        bool isError = false)
    {
        OriginalPath = originalPath;
        NewPath = newPath;
        IsConflict = isConflict;
        IsError = isError;
    }
}
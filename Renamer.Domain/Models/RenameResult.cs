namespace Renamer.Domain.Models;

public class RenameResult
{
    public RenamingFile Original { get; }
    public RenamingFile Current { get; }
    public string? RuleName { get; }
    public RenameStatus Status { get; }
    public string? ErrorMessage { get; }

    private RenameResult(RenamingFile original, RenamingFile current, RenameStatus status, string? ruleName = null,
        string? errorMessage = null)
    {
        Original = original;
        Current = current;
        Status = status;
        RuleName = ruleName;
        ErrorMessage = errorMessage;
    }
    public static RenameResult Success(
        RenamingFile original,
        RenamingFile current,
        string ruleName)
        => new(original, current, RenameStatus.Success, ruleName);

    public static RenameResult Skipped(RenamingFile file)
        => new(file, file, RenameStatus.Skipped);

    public static RenameResult Conflict(
        RenamingFile original,
        RenamingFile attempted)
        => new(original, attempted, RenameStatus.Conflict);

    public static RenameResult Error(
        RenamingFile original,
        string message)
        => new(original, original, RenameStatus.Error, errorMessage: message);
}
using Renamer.Domain.Enums;

namespace Renamer.Domain.Models;

public class RenameResult
{
    public RenamingFile Original { get; }
    public RenamingFile Final { get; }
    public RenameStatus Status { get; }
    public RuleFailure? Failure { get; }

    private RenameResult(
        RenamingFile original,
        RenamingFile final,
        RenameStatus status,
        RuleFailure? failure = null)
    {
        Original = original;
        Final = final;
        Status = status;
        Failure = failure;
    }

    public static RenameResult Success(
        RenamingFile original,
        RenamingFile final)
        => new(original, final, RenameStatus.Success);
    public static RenameResult Skipped(
        RenamingFile original,
        RenamingFile final)
        => new(original, final, RenameStatus.Skipped);

    public static RenameResult Failed(
        RenamingFile original,
        RenamingFile current,
        string ruleName,
        RuleError error)
        => new(original, current, RenameStatus.Failed, new RuleFailure(ruleName, error));
}
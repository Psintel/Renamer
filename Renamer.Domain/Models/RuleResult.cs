using Renamer.Domain.Enums;

namespace Renamer.Domain.Models;

public class RuleResult
{
    public RenamingFile File { get; }
    public RenameStatus Status { get; }
    public string RuleName { get; }
    public RuleError? Error { get; }
    
    private RuleResult(RenamingFile file, RenameStatus status, string ruleName, RuleError? error = null)
    {
        File = file;
        Status = status;
        RuleName = ruleName;
        Error = error;
    }

    public static RuleResult Success(RenamingFile file, string ruleName)
        => new(file, RenameStatus.Success, ruleName);
    
    public static RuleResult Skipped(RenamingFile file, string ruleName)
        => new(file, RenameStatus.Skipped, ruleName);
    
    public static RuleResult Failed(RenamingFile file, string ruleName, RuleError error)
        => new(file, RenameStatus.Failed, ruleName, error); 
}
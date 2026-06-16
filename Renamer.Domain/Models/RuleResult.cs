using Renamer.Domain.Enums;

namespace Renamer.Domain.Models;

public class RuleResult
{
    public RenamingFile File { get; }
    public RuleExecutionStatus Status { get; }
    public RuleError? Error { get; }
    
    private RuleResult(RenamingFile file, RuleExecutionStatus status, RuleError? error = null)
    {
        File = file;
        Status = status;
        Error = error;
    }

    public static RuleResult Success(RenamingFile file)
        => new(file, RuleExecutionStatus.Success);
    
    public static RuleResult Skipped(RenamingFile file)
        => new(file, RuleExecutionStatus.Skipped);
    
    public static RuleResult Failed(RenamingFile file, RuleError error)
        => new(file, RuleExecutionStatus.Failed, error); 
}
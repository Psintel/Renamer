using Renamer.Domain.Enums;

namespace Renamer.Domain.Models;

public class RuleResult
{
    public RenamingFile File { get; }
    public RuleExecutionStatus Status { get; }
    public string? ErrorMessage { get; }
    
    private RuleResult(RenamingFile file, RuleExecutionStatus status, string? errorMessage = null)
    {
        File = file;
        Status = status;
        Status = status;
    }

    public static RuleResult Success(RenamingFile file)
        => new(file, RuleExecutionStatus.Success);
    
    public static RuleResult Skipped(RenamingFile file)
        => new(file, RuleExecutionStatus.Skipped);
    
    public static RuleResult Failed(RenamingFile file, string error)
        => new(file, RuleExecutionStatus.Failed, error); 
}
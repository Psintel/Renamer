using Renamer.Domain.Enums;
using Renamer.Domain.Models;

namespace Renamer.Domain.Pipeline;

public class PipelineResult
{
    public IReadOnlyList<RenameResult> Results { get; }
    public bool Failed { get; }
    public bool HasErrors { get; }

    public PipelineResult(IEnumerable<RenameResult> results)
    {
        Results = results.ToList();
        Failed = Results.Any(r => r.RuleResult.Status == RuleExecutionStatus.Failed);
        HasErrors = Results.Any(r => r.RuleResult.Error.Code != null);
    }
}
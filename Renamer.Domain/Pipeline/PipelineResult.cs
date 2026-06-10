using Renamer.Domain.Models;

namespace Renamer.Domain.Pipeline;

public class PipelineResult
{
    public IReadOnlyList<RenameResult> Results { get; }
    public bool HasConflicts { get; }
    public bool HasErrors { get; }

    public PipelineResult(IEnumerable<RenameResult> results)
    {
        Results = results.ToList();
        HasConflicts = Results.Any(r => r.Status == RenameStatus.Conflict);
        HasErrors = Results.Any(r => r.Status == RenameStatus.Error);
    }
}
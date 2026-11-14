using Renamer.Domain.Enums;

namespace Renamer.Domain.Models;

public class PipelineResult
{
    public IReadOnlyList<RenameResult> Results { get; }
    public bool HasFailures => Results.Any(x => x.Status == RenameStatus.Failed);

    public PipelineResult(IEnumerable<RenameResult> results)
    {
        Results = results.ToList();
    }
}
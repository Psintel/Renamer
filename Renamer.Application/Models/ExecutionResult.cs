using Renamer.Domain.Enums;

namespace Renamer.Application.Models;

public sealed class ExecutionResult
{
    public IReadOnlyList<FileExecutionResult> Items { get; }

    public int RenamedCount { get; }
    public int FailedCount { get; }
    public int SkippedCount { get; }

    public bool HasErrors => FailedCount > 0;

    public ExecutionResult(IEnumerable<FileExecutionResult> items)
    {
        Items = items.ToList();

        RenamedCount = Items.Count(x =>
            x.Status == ExecutionStatus.Renamed);

        FailedCount = Items.Count(x =>
            x.Status == ExecutionStatus.Failed);

        SkippedCount = Items.Count(x =>
            x.Status == ExecutionStatus.Skipped);
    }
}
using System.Linq;

namespace Renamer.Application.Models;

public sealed record BatchExecutionResult(
    IReadOnlyList<RenameOperation> CompletedOperations,
    IReadOnlyList<RenameOperation> FailedOperations,
    string? ErrorMessage)
{
    public bool IsSuccess => FailedOperations.Count == 0;

    public RenameOperation? FailedOperation => FailedOperations.FirstOrDefault();
}

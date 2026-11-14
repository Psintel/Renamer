namespace Renamer.Application.Models;

public sealed record BatchExecutionResult(IReadOnlyList<RenameOperation> CompletedOperations, RenameOperation? FailedOperation, string? ErrorMessage)
{
    public bool IsSuccess => FailedOperation is null;
}
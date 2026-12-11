using System.Linq;

namespace Renamer.Application.Models;

/// <summary>
/// The result of the execution of a batch of the rename.
/// </summary>
/// <param name="CompletedOperations">The operations that have been executed.</param>
/// <param name="FailedOperations">
/// The operations that have not been executed: the operations that block the batch and
/// the operation that has thrown an exception.
/// </param>
/// <param name="ErrorMessage">The message of the failure of the batch.</param>
public sealed record BatchExecutionResult(
    IReadOnlyList<RenameOperation> CompletedOperations,
    IReadOnlyList<RenameOperation> FailedOperations,
    string? ErrorMessage)
{
    public bool IsSuccess => FailedOperations.Count == 0;

    /// <summary>
    /// The first failed operation of the batch: the operation that has stopped it.
    /// </summary>
    public RenameOperation? FailedOperation => FailedOperations.FirstOrDefault();
}

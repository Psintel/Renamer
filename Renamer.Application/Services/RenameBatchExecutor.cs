using Renamer.Application.Interfaces;
using Renamer.Application.Models;

namespace Renamer.Application.Services;

public sealed class RenameBatchExecutor
{
    private readonly IFileSystem _fileSystem;
    private readonly StringComparer _comparer;

    public RenameBatchExecutor(IFileSystem fileSystem)
    {
        _fileSystem = fileSystem;
        _comparer = PathComparison.Comparer;
    }

    public BatchExecutionResult Execute(RenameBatch batch)
    {
        var completed = new List<RenameOperation>();

        var blocked = FindBlockedOperations(batch);

        if (blocked.Count > 0)
        {
            return new BatchExecutionResult(
                completed,
                blocked,
                "Batch cannot be executed");
        }

        foreach (var operation in batch.Operations)
        {
            try
            {
                _fileSystem.MoveFile(
                    operation.SourcePath,
                    operation.DestinationPath);

                completed.Add(operation);
            }
            catch (Exception ex)
            {
                return new BatchExecutionResult(
                    completed,
                    new[] { operation },
                    ex.Message);
            }
        }

        return new BatchExecutionResult(
            completed,
            Array.Empty<RenameOperation>(),
            null);
    }

    /// <summary>
    /// The operations of the batch that cannot be executed: the source of the operation does
    /// not exist or the destination is occupied by a file that the batch does not free.
    /// </summary>
    /// <remarks>
    /// Every operation of the batch is checked, not only the first one: a chain that is blocked
    /// in the middle has to be detected before the rename starts, otherwise the files of the
    /// chain are renamed one by one and the batch fails in the middle of the rename.
    /// The destination of an operation is free when an operation of the batch that has already
    /// been executed has moved the file away from it.
    /// </remarks>
    private List<RenameOperation> FindBlockedOperations(RenameBatch batch)
    {
        var blocked = new List<RenameOperation>();

        // The paths that are free at the moment of the operation: the files that the previous
        // operations of the batch have moved away.
        var freed = new HashSet<string>(_comparer);

        foreach (var operation in batch.Operations)
        {
            var isTemporary = IsTemporaryPath(batch, operation.SourcePath);

            if (!isTemporary && !_fileSystem.FileExists(operation.SourcePath))
            {
                blocked.Add(operation);
            }
            else if (!freed.Contains(operation.DestinationPath)
                && !_comparer.Equals(operation.SourcePath, operation.DestinationPath)
                && _fileSystem.FileExists(operation.DestinationPath))
            {
                blocked.Add(operation);
            }

            if (!isTemporary)
            {
                freed.Add(operation.SourcePath);
            }
        }

        return blocked;
    }

    /// <summary>
    /// The path is the temporary file of the batch: the file does not exist before the batch
    /// is executed.
    /// </summary>
    private bool IsTemporaryPath(RenameBatch batch, string path)
        => batch.TemporaryPath is not null
        && _comparer.Equals(path, batch.TemporaryPath);
}

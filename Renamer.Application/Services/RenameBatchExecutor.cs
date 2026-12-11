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

    private List<RenameOperation> FindBlockedOperations(RenameBatch batch)
    {
        var blocked = new List<RenameOperation>();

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

    private bool IsTemporaryPath(RenameBatch batch, string path)
        => batch.TemporaryPath is not null
        && _comparer.Equals(path, batch.TemporaryPath);
}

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

        if (!CanExecuteBatch(batch))
        {
            return new BatchExecutionResult(
                completed,
                batch.Operations[0],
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
                    operation,
                    ex.Message);
            }
        }

        return new BatchExecutionResult(
            completed,
            null,
            null);
    }
    private bool CanExecuteBatch(RenameBatch batch)
    {
        foreach (var operation in batch.Operations)
        {
            if (batch.TemporaryPath is not null && _comparer.Equals(operation.SourcePath, batch.TemporaryPath))
            {
                continue;
            }

            if (!_fileSystem.FileExists(operation.SourcePath))
                return false;
        }

        var freeDestination = batch.Operations[0].DestinationPath;

        return !_fileSystem.FileExists(freeDestination);
    }
}
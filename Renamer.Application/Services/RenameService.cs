using Renamer.Application.Interfaces;
using Renamer.Application.Models;
using Renamer.Domain.Enums;
using Renamer.Domain.Models;
using Renamer.Domain.Pipeline;

namespace Renamer.Application.Services;

public class RenameService : IRenameService
{
    private readonly IFileSystem _fileSystem;
    private readonly IRuleFactory _ruleFactory;
    private readonly IFileMapper _fileMapper;
    private readonly RenameBatchExecutor _batchExecutor;
    private readonly IRenamePlanner _renamePlanner;

    public RenameService(
        IFileSystem fileSystem,
        IRuleFactory ruleFactory,
        IFileMapper fileMapper,
        RenameBatchExecutor batchExecutor,
        RenamePlanner renamePlanner
    )
    {
        _fileSystem = fileSystem;
        _ruleFactory = ruleFactory;
        _fileMapper = fileMapper;
        _batchExecutor = batchExecutor;
        _renamePlanner = renamePlanner;
    }

    private PipelineResult Calculate(RenameRequest request)
    {
        var rules = request.Rules.Where(x => x.IsEnabled).Select(_ruleFactory.CreateRule).ToList();

        var files = request.FilePaths.Select(x => _fileMapper.CreateRenamingFile(x)).ToList();

        return new RenamePipeline(rules).Execute(files);
    }

    public PreviewResult Preview(RenameRequest request)
    {
        var pipelineResult = Calculate(request);

        var previewItems = PreviewMapper.Map(pipelineResult);

        var previewItemsWithConflicts = ConflictDetector.FindConflicts(previewItems);

        // The names that are freed by the rename: the files that leave their path.
        var freedNames = previewItemsWithConflicts
            .Where(x =>
                x.Status == RenameStatus.Success
                && PathComparison.FreesName(x.OriginalPath, x.NewPath)
            )
            .Select(x => x.OriginalPath)
            .ToHashSet(PathComparison.Comparer);

        previewItemsWithConflicts = previewItemsWithConflicts
            .Select(x =>
                x.Conflict == Enums.ConflictKind.None
                    && IsExternal(x, freedNames)
                        ? x with
                        {
                            Conflict = Enums.ConflictKind.External,
                        }
                        : x
            )
            .ToList();
        return new PreviewResult(previewItemsWithConflicts);
    }

    /// <summary>
    /// The destination of the file is occupied by a file of the disk that is not renamed.
    /// </summary>
    /// <remarks>
    /// The destination of a file that is renamed by another file of the list is not a conflict:
    /// the file that occupies the name now leaves it.
    /// </remarks>
    private bool IsExternal(PreviewItem x, HashSet<string> freedNames) =>
        x.Status == RenameStatus.Success
        && PathComparison.FreesName(x.OriginalPath, x.NewPath)
        && !freedNames.Contains(x.NewPath)
        && _fileSystem.FileExists(x.NewPath);

    public ExecutionResult Execute(RenameRequest request)
    {
        var pipelineResult = Calculate(request);

        var renameOperations = RenameOperationMapper.Map(pipelineResult);

        var collisions = ConflictDetector.DetectCollisions(
            renameOperations,
            PathComparison.Comparer
        );

        if (collisions.Any())
        {
            throw new IOException(
                "The following files would be overwritten: "
                    + string.Join(", ", collisions.Select(x => x.DestinationPath))
            );
        }

        var renameBatches = _renamePlanner.BuildPlan(
            renameOperations,
            _fileSystem.GenerateTemporaryPath
        );

        var tracker = new FileLocationTracker(renameOperations, PathComparison.Comparer);

        var batchResults = new List<(RenameBatch Batch, BatchExecutionResult Result)>();

        foreach (var batch in renameBatches)
        {
            var result = _batchExecutor.Execute(batch);

            foreach (var operation in result.CompletedOperations)
                tracker.Apply(operation);

            batchResults.Add((batch, result));
        }

        return BuildExecutionResult(pipelineResult, renameOperations, batchResults, tracker);
    }

    private ExecutionResult BuildExecutionResult(
        PipelineResult pipelineResult,
        IReadOnlyList<RenameOperation> operations,
        IReadOnlyList<(RenameBatch Batch, BatchExecutionResult Result)> batchResults,
        FileLocationTracker tracker
    )
    {
        var comparer = PathComparison.Comparer;

        var destinations = operations.ToDictionary(
            x => x.SourcePath,
            x => x.DestinationPath,
            comparer
        );

        var failures = new Dictionary<string, string>(comparer);

        foreach (var (batch, result) in batchResults)
        {
            if (result.IsSuccess)
                continue;

            // The error belongs to the file of the failed operation, not to every file of
            // the batch: the other files of the batch are not renamed, but they have no
            // error of their own.
            foreach (var operation in result.FailedOperations)
            {
                var originalPath = GetOriginalPath(batch, operation);

                if (originalPath is null)
                    continue;

                failures[originalPath] = result.ErrorMessage ?? "Batch execution failed.";
            }
        }

        var items = new List<FileExecutionResult>();

        foreach (var file in pipelineResult.Results)
        {
            var originalPath = Path.Join(file.Original.DirectoryPath, file.Original.Name);

            if (file.Status == RenameStatus.Failed)
            {
                items.Add(
                    new FileExecutionResult(
                        originalPath,
                        originalPath,
                        ExecutionStatus.Failed,
                        file.Failure?.Error.Message
                    )
                );

                continue;
            }

            if (!destinations.TryGetValue(originalPath, out var destination))
            {
                items.Add(
                    new FileExecutionResult(originalPath, originalPath, ExecutionStatus.Skipped)
                );

                continue;
            }

            var currentPath = tracker.GetCurrentPath(originalPath);

            if (failures.TryGetValue(originalPath, out var error))
            {
                items.Add(
                    new FileExecutionResult(
                        originalPath,
                        currentPath,
                        ExecutionStatus.Failed,
                        error
                    )
                );

                continue;
            }

            var status = comparer.Equals(currentPath, destination)
                ? ExecutionStatus.Renamed
                : ExecutionStatus.Failed;

            items.Add(new FileExecutionResult(originalPath, currentPath, status));
        }

        return new ExecutionResult(items);
    }

    /// <summary>
    /// The path of the file of the list that the operation of the batch belongs to.
    /// </summary>
    /// <remarks>
    /// The operation that moves the temporary file of a cycle belongs to the file that is
    /// moved to the temporary file at the beginning of the cycle.
    /// </remarks>
    private static string? GetOriginalPath(RenameBatch batch, RenameOperation operation)
    {
        if (batch.TemporaryPath is not null
            && PathComparison.Comparer.Equals(operation.SourcePath, batch.TemporaryPath))
        {
            return batch.Operations.Count > 0
                ? batch.Operations[0].SourcePath
                : null;
        }

        return operation.SourcePath;
    }
}

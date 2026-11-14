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

    public RenameService(IFileSystem fileSystem, IRuleFactory ruleFactory, IFileMapper fileMapper,
        RenameBatchExecutor batchExecutor, RenamePlanner renamePlanner)
    {
        _fileSystem = fileSystem;
        _ruleFactory = ruleFactory;
        _fileMapper = fileMapper;
        _batchExecutor = batchExecutor;
        _renamePlanner = renamePlanner;
    }

    private PipelineResult Calculate(RenameRequest request)
    {
        var rules = request.Rules
            .Where(x => x.IsEnabled)
            .Select(_ruleFactory.CreateRule)
            .ToList();

        var files = request.FilePaths
            .Select(x => _fileMapper.CreateRenamingFile(x))
            .ToList();

        return new RenamePipeline(rules).Execute(files);
    }

    public PreviewResult Preview(RenameRequest request)
    {
        var pipelineResult = Calculate(request);

        var previewItems = PreviewMapper.Map(pipelineResult);

        var previewItemsWithConflicts = ConflictDetector.FindConflicts(previewItems);

        return new PreviewResult(previewItemsWithConflicts);
    }

    public ExecutionResult Execute(RenameRequest request)
    {
        var pipelineResult = Calculate(request);

        var renameOperations = RenameOperationMapper.Map(pipelineResult);

        var collisions = ConflictDetector.DetectCollisions(renameOperations, PathComparison.Comparer);

        if (collisions.Any())
        {
            throw new IOException();
        }

        var renameBatches = _renamePlanner.BuildPlan(renameOperations, CreateTemporaryPath);

        var tracker = new FileLocationTracker(renameOperations, PathComparison.Comparer);

        var batchResults =
            new List<(RenameBatch Batch, BatchExecutionResult Result)>();

        foreach (var batch in renameBatches)
        {
            var result = _batchExecutor.Execute(batch);

            foreach (var operation in result.CompletedOperations)
                tracker.Apply(operation);

            batchResults.Add((batch, result));
        }

        return BuildExecutionResult(pipelineResult, renameOperations, batchResults, tracker);
    }

    private static string CreateTemporaryPath(string sourcePath)
    {
        var directory = Path.GetDirectoryName(sourcePath);

        return Path.Combine(directory, $".renamer-{Guid.NewGuid():N}.tmp");
    }

    private ExecutionResult BuildExecutionResult(
        PipelineResult pipelineResult,
        IReadOnlyList<RenameOperation> operations,
        IReadOnlyList<(RenameBatch Batch, BatchExecutionResult Result)> batchResults,
        FileLocationTracker tracker)
    {
        var comparer = PathComparison.Comparer;

        var destinations = operations.ToDictionary(
            x => x.SourcePath,
            x => x.DestinationPath,
            comparer);

        var failures = new Dictionary<string, string>(comparer);

        foreach (var (batch, result) in batchResults)
        {
            if (result.IsSuccess)
                continue;

            foreach (var originalPath in batch.OriginalPaths)
            {
                failures[originalPath] =
                    result.ErrorMessage ?? "Batch execution failed.";
            }
        }

        var items = new List<FileExecutionResult>();

        foreach (var file in pipelineResult.Results)
        {
            var originalPath = Path.Join(
                file.Original.DirectoryPath,
                file.Original.Name);

            if (file.Status == RenameStatus.Failed)
            {
                items.Add(new FileExecutionResult(
                    originalPath,
                    originalPath,
                    ExecutionStatus.Failed,
                    file.Failure?.Error.Message));

                continue;
            }

            if (!destinations.TryGetValue(originalPath, out var destination))
            {
                items.Add(new FileExecutionResult(
                    originalPath,
                    originalPath,
                    ExecutionStatus.Skipped));

                continue;
            }

            var currentPath = tracker.GetCurrentPath(originalPath);

            if (failures.TryGetValue(originalPath, out var error))
            {
                items.Add(new FileExecutionResult(
                    originalPath,
                    currentPath,
                    ExecutionStatus.Failed,
                    error));

                continue;
            }

            var status = comparer.Equals(currentPath, destination)
                ? ExecutionStatus.Renamed
                : ExecutionStatus.Failed;

            items.Add(new FileExecutionResult(
                originalPath,
                currentPath,
                status));
        }

        return new ExecutionResult(items);
    }
}
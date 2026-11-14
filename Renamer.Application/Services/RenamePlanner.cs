using Renamer.Application.Interfaces;
using Renamer.Application.Models;

namespace Renamer.Application.Services;

public class RenamePlanner : IRenamePlanner
{
    private readonly StringComparer _comparer;

    public RenamePlanner(StringComparer comparer)
    {
        _comparer = comparer;
    }

    public IReadOnlyList<RenameBatch> BuildPlan(
        IReadOnlyList<RenameOperation> operations,
        Func<string, string> createTemporaryPath)
    {
        var reverse = operations.ToDictionary(
            x => x.DestinationPath,
            x => x,
            _comparer);

        var sources = operations
            .Select(x => x.SourcePath)
            .ToHashSet(_comparer);

        var batches = new List<RenameBatch>();
        var visited = new HashSet<string>(_comparer);

        foreach (var operation in operations)
        {
            if (sources.Contains(operation.DestinationPath))
                continue;

            var batch = BuildChain(operation.DestinationPath, reverse);
            batches.Add(batch);

            foreach (var step in batch.Operations)
                visited.Add(step.SourcePath);
        }

        foreach (var operation in operations)
        {
            if (visited.Contains(operation.SourcePath))
                continue;

            var cycle = BuildCycle(operation.SourcePath, reverse, createTemporaryPath);
            batches.Add(cycle);

            foreach (var step in cycle.Operations)
            {
                if (sources.Contains(step.SourcePath))
                    visited.Add(step.SourcePath);
            }
        }

        return batches;
    }

    private RenameBatch BuildCycle(
        string start,
        Dictionary<string, RenameOperation> reverse,
        Func<string, string> createTemporaryPath)
    {
        var steps = new List<RenameOperation>();
        var originals = new List<string> { start };

        var temp = createTemporaryPath(start);
        steps.Add(new RenameOperation(start, temp));

        var destination = start;
        while (reverse.TryGetValue(destination, out var operation))
        {
            if (_comparer.Equals(operation.SourcePath, start))
                break;

            steps.Add(operation);
            originals.Add(operation.SourcePath);
            destination = operation.SourcePath;
        }

        steps.Add(new RenameOperation(temp, destination));
        return new RenameBatch(steps, originals, temp);
    }

    private RenameBatch BuildChain(
        string destination,
        Dictionary<string, RenameOperation> reverse)
    {
        var steps = new List<RenameOperation>();
        while (reverse.TryGetValue(destination, out var operation))
        {
            steps.Add(operation);
            destination = operation.SourcePath;
        }

        return new RenameBatch(steps, steps.Select(x => x.SourcePath).ToList());
    }
}
using Renamer.Application.Models;

namespace Renamer.Application.Services;

public sealed class FileLocationTracker
{
    private readonly Dictionary<string, string> _locations;
    private readonly Dictionary<string, string> _owners;

    public FileLocationTracker(IEnumerable<RenameOperation> operations, StringComparer comparer)
    {
        _locations = new Dictionary<string, string>(comparer);
        _owners = new Dictionary<string, string>(comparer);

        foreach (var operation in operations)
        {
            _locations[operation.SourcePath] = operation.SourcePath;
            _owners[operation.SourcePath] = operation.SourcePath;
        }
    }

    public void Apply(RenameOperation operation)
    {
        if (!_owners.Remove(operation.SourcePath, out var original))
        {
            throw new InvalidOperationException(
                $"No tracked file at '{operation.SourcePath}'.");
        }

        _owners[operation.DestinationPath] = original;
        _locations[original] = operation.DestinationPath;
    }

    public string GetCurrentPath(string originalPath)
    {
        return _locations[originalPath];
    }
}
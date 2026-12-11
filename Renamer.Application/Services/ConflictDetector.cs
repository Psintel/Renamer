using Renamer.Application.Enums;
using Renamer.Application.Models;
using Renamer.Domain.Enums;

namespace Renamer.Application.Services;

public static class ConflictDetector
{
    /// <summary>
    /// Finds the internal conflicts: two files of the list are renamed to the same name.
    /// </summary>
    /// <remarks>
    /// Only the files that are really renamed take part in it. A file that keeps its name is
    /// not guilty, it is the victim of the conflict. The file that takes the name of such a
    /// file is reported as an external conflict, because the name is occupied on the disk.
    /// </remarks>
    public static IReadOnlyList<PreviewItem> FindConflicts(IEnumerable<PreviewItem> items)
    {
        var source = items.ToList();

        var conflictingPaths = source
            .Where(IsRenamed)
            .GroupBy(x => x.NewPath, PathComparison.Comparer)
            .Where(x => x.Count() > 1)
            .Select(g => g.Key)
            .ToHashSet(PathComparison.Comparer);

        return source
            .Select(x =>
                x with
                {
                    Conflict = IsRenamed(x) && conflictingPaths.Contains(x.NewPath)
                        ? ConflictKind.Internal
                        : ConflictKind.None,
                }
            )
            .ToList();
    }

    /// <summary>
    /// The file is renamed: the rule was applied and the name of the file is changed.
    /// </summary>
    private static bool IsRenamed(PreviewItem item)
        => item.Status == RenameStatus.Success
        && PathComparison.IsRenamed(item.OriginalPath, item.NewPath);

    public static IReadOnlyList<PathCollision> DetectCollisions(
        IEnumerable<RenameOperation> operations,
        StringComparer comparer
    )
    {
        return operations
            .GroupBy(x => x.DestinationPath, comparer)
            .Where(x => x.Count() > 1)
            .Select(group => new PathCollision(group.Key, group.Select(x => x.SourcePath).ToList()))
            .ToList();
    }
}

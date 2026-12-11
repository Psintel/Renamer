using Renamer.Application.Enums;
using Renamer.Application.Models;
using Renamer.Domain.Enums;
using Renamer.Domain.Models;

namespace Renamer.Application.Services;

public static class PreviewMapper
{
    public static List<PreviewItem> Map(PipelineResult result)
    {
        return result
            .Results.Select(r => new PreviewItem(
                Path.Join(r.Original.DirectoryPath, r.Original.Name),
                GetFinalPath(r),
                r.Status,
                r.Failure?.RuleName,
                r.Failure?.Error,
                ConflictKind.None
            ))
            .ToList();
    }

    /// <summary>
    /// The name of the file after the rename.
    /// </summary>
    /// <remarks>
    /// A failed file is not renamed at all: the rules are applied to the copy of the file,
    /// so the file keeps its original name even if the rules before the failed one have
    /// changed it.
    /// </remarks>
    private static string GetFinalPath(RenameResult result)
    {
        if (result.Status == RenameStatus.Failed)
        {
            return Path.Join(result.Original.DirectoryPath, result.Original.Name);
        }

        return Path.Join(result.Final.DirectoryPath, result.Final.Name);
    }
}

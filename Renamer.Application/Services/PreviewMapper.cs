using Renamer.Application.Enums;
using Renamer.Application.Models;
using Renamer.Domain.Models;

namespace Renamer.Application.Services;

public static class PreviewMapper
{
    public static List<PreviewItem> Map(PipelineResult result)
    {
        return result
            .Results.Select(r => new PreviewItem(
                Path.Join(r.Original.DirectoryPath, r.Original.Name),
                Path.Join(r.Final.DirectoryPath, r.Final.Name),
                r.Status,
                r.Failure?.RuleName,
                r.Failure?.Error,
                ConflictKind.None
            ))
            .ToList();
    }
}

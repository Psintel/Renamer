using Renamer.Application.Models;
using Renamer.Domain.Enums;
using Renamer.Domain.Models;

namespace Renamer.Application.Services;

public static class RenameOperationMapper
{
    public static IReadOnlyList<RenameOperation> Map(PipelineResult result)
    {
        return result.Results
            .Where(x => x.Status == RenameStatus.Success)
            .Select(x => new RenameOperation(
                Path.Join(x.Original.DirectoryPath, x.Original.Name),
                Path.Join(x.Final.DirectoryPath, x.Final.Name)))
            .Where(x => x.SourcePath != x.DestinationPath)
            .ToList();
    }
}
using Renamer.Application.Enums;
using Renamer.Domain.Enums;

namespace Renamer.Application.Models;

public class PreviewResult
{
    public IReadOnlyList<PreviewItem> Items { get; }
    public bool HasConflicts { get; }
    public bool HasErrors { get; }

    public PreviewResult(IEnumerable<PreviewItem> items)
    {
        Items = items.ToList();
        HasConflicts = Items.Any(x => x.Conflict != ConflictKind.None);
        HasErrors = Items.Any(x => x.Status == RenameStatus.Failed);
    }
}

namespace Renamer.Application.Models;

public class PreviewResult
{
    public IReadOnlyList<PreviewItem> Items { get; }
    public bool IsFailed { get; }
    public bool HasErrors { get; }

    public PreviewResult(IEnumerable<PreviewItem> items)
    {
        Items = items.ToList();
        IsFailed = Items.Any(x => x.IsFailed);
        HasErrors = Items.Any(x => x.HasErrors);
    }
}
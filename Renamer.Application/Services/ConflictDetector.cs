using Renamer.Application.Models;

namespace Renamer.Application.Services;

public static class ConflictDetector
{
    public static void Detect(List<PreviewItem> previewItems)
    {
        var duplicates = previewItems.GroupBy(x => x.NewPath).Where(x => x.Count() > 1).SelectMany(x => x);

        foreach (var duplicateItem in duplicates)
        {
            duplicateItem.IsConflict = true;
        }
    }
}
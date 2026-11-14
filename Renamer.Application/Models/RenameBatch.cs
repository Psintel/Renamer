namespace Renamer.Application.Models;

public sealed record RenameBatch(
    IReadOnlyList<RenameOperation> Operations,
    IReadOnlyList<string> OriginalPaths,
    string? TemporaryPath = null);
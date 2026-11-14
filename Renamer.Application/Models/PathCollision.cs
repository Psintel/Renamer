namespace Renamer.Application.Models;

public sealed record PathCollision(
    string DestinationPath,
    IReadOnlyList<string> SourcePaths);
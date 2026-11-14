namespace Renamer.Application.Models;

public sealed record RenameOperation(
    string SourcePath,
    string DestinationPath);
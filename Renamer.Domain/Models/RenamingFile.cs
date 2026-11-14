namespace Renamer.Domain.Models;

public sealed class RenamingFile
{
    public string DirectoryPath { get; }
    public string Name { get; }

    public RenamingFile(string directoryPath, string name)
    {
        DirectoryPath = directoryPath;
        Name = name;
    }

    public RenamingFile WithName(string name)
        => new(DirectoryPath, name);
}
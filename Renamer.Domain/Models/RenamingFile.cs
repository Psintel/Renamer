namespace Renamer.Domain.Models;

public class RenamingFile
{
    public string Path { get; }
    public string Name { get; }

    public RenamingFile()
    {
        
    }

    public RenamingFile(string path)
    {
        Name = System.IO.Path.GetFileName(path);
        Path = System.IO.Path.GetDirectoryName(path);
    }

    public RenamingFile(string path, string name)
    {
        Name = name;
        Path = path;
    }
}
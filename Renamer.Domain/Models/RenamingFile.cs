namespace Renamer.Domain.Models;

public class RenamingFile
{
    public string Path { get; set; }
    public string Name { get; set; }

    public RenamingFile()
    {
        
    }

    public RenamingFile(string path)
    {
        Name = System.IO.Path.GetFileName(path);
        Path = System.IO.Path.GetFileNameWithoutExtension(path);
    }
}
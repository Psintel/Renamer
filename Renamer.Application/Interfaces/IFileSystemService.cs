namespace Renamer.Application.Interfaces;

public interface IFileSystemService
{
    IEnumerable<string> GetFiles(string path, bool recursive);
    void Rename(string oldPath, string newPath);
}
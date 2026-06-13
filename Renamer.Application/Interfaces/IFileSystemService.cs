namespace Renamer.Application.Interfaces;

public interface IFileSystemService
{
    bool FileExists(string path);
    void Rename(string oldPath, string newPath);
}
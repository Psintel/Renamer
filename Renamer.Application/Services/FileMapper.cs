using Renamer.Application.Interfaces;
using Renamer.Domain.Models;

namespace Renamer.Application.Services;

public class FileMapper : IFileMapper
{
    public RenamingFile CreateRenamingFile(string path)
    {
        var directory = Path.GetDirectoryName(path) ?? String.Empty;
        var fileName = Path.GetFileName(path);
        return new RenamingFile(directory, fileName);
    }
}
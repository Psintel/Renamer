using Renamer.Application.Models;

namespace Renamer.Application.Interfaces;

public interface IFileSystemService
{
    Task<ExecutionResult> RenameAsync(string originalPath, string newPath);
}
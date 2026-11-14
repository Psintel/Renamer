using Renamer.Domain.Models;

namespace Renamer.Application.Interfaces;

public interface IFileMapper
{
    RenamingFile CreateRenamingFile(string path);
}
using Renamer.Application.DTOs;

namespace Renamer.Application.Interfaces;

public interface IProjectService
{
    Task SaveAsync(ProjectDto project, string path);
    Task<ProjectDto> LoadAsync(string path);
}
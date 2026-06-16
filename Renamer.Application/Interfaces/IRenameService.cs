using Renamer.Application.Models;

namespace Renamer.Application.Interfaces;

public interface IRenameService
{
    Task<PreviewResult> PreviewAsync(RenameRequest request);
    Task<ExecutionResult> ExecuteAsync(PreviewResult preview);
}
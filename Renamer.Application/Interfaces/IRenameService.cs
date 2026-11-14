using Renamer.Application.Models;

namespace Renamer.Application.Interfaces;

public interface IRenameService
{
    PreviewResult Preview(RenameRequest request);
    ExecutionResult Execute(RenameRequest preview);
}
using Renamer.Application.Models;

namespace Renamer.Application.Interfaces;

public interface IRenamePlanner
{
    IReadOnlyList<RenameBatch> BuildPlan(IReadOnlyList<RenameOperation> operations,
        Func<string, string> createTemporaryPath);
}
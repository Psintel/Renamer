using System.Collections.Generic;
using System.Threading.Tasks;

namespace Renamer.App.Interfaces;

public interface IDialogService
{
    Task<bool> ShowConflictsAsync(IReadOnlyList<string> paths);
}

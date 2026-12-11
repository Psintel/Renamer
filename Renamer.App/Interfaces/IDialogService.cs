using System.Collections.Generic;

namespace Renamer.App.Interfaces;

public interface IDialogService
{
    void ShowConflicts(IReadOnlyList<string> paths);
}

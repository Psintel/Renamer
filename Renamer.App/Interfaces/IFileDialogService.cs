using System.Collections.Generic;
using System.Threading.Tasks;

namespace Renamer.App.Interfaces;

public interface IFileDialogService
{
    Task<IReadOnlyList<string>> OpenFilesAsync();

    Task<string?> OpenFolderAsync();
}

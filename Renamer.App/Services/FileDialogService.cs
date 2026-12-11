using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Platform.Storage;
using Renamer.App.Interfaces;

namespace Renamer.App.Services;

public class FileDialogService : IFileDialogService
{
    private readonly Window _window;
    public FileDialogService(Window window)
    {
        _window = window;
    }
    public async Task<IReadOnlyList<string>> OpenFilesAsync()
    {
        var files = await _window.StorageProvider.OpenFilePickerAsync(
            new FilePickerOpenOptions()
            {
                AllowMultiple = true
            });
        return files.Select(x => Path.GetFullPath(x.Path.LocalPath)).ToList();
    }
}

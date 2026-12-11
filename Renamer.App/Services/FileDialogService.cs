using System;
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
        IReadOnlyList<IStorageFile> files;

        try
        {
            files = await _window.StorageProvider.OpenFilePickerAsync(
                new FilePickerOpenOptions()
                {
                    AllowMultiple = true
                });
        }
        catch (Exception ex)
        {
            throw new FileDialogFailedException(ex);
        }

        return files.Select(x => Path.GetFullPath(x.Path.LocalPath)).ToList();
    }

    public async Task<string?> OpenFolderAsync()
    {
        IReadOnlyList<IStorageFolder> folders;

        try
        {
            folders = await _window.StorageProvider.OpenFolderPickerAsync(
                new FolderPickerOpenOptions
                {
                    AllowMultiple = false
                });
        }
        catch (Exception ex)
        {
            throw new FileDialogFailedException(ex);
        }

        return folders.Count == 0
            ? null
            : Path.GetFullPath(folders[0].Path.LocalPath);
    }
}

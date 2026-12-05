using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using Renamer.App.Models;
using Renamer.Application.Models;
using Renamer.Application.Services;
using Renamer.Domain.Enums;

namespace Renamer.App.ViewModels;

public class FileListViewModel : ViewModelBase, IDisposable
{
    public event EventHandler? FilesChanged;
    private readonly ObservableCollection<FileRowViewModel> _files = new();
    public ReadOnlyObservableCollection<FileRowViewModel> Files { get; }
    
    public FileListViewModel()
    {
        Files = new ReadOnlyObservableCollection<FileRowViewModel>(_files);
    }
    private int _selectedCount;
    public int SelectedCount
    {
        get => _selectedCount;
        private set => SetField(ref _selectedCount, value);
    }

    public void AddFile(string path)
    {
        var fullPath = Path.GetFullPath(path);
        
        if (_files.Any(x => PathComparison.Comparer.Equals(x.OriginalPath, fullPath)))
        {
            return;
        }

        var row = new FileRowViewModel(fullPath);

        row.PropertyChanged += OnRowPropertyChanged;

        _files.Add(row);

        RefreshSelectedCount();
        
        FilesChanged?.Invoke(this, EventArgs.Empty);
    }


    public void DeleteSelected()
    {
        var rows = _files.Where(x => x.IsSelected).ToList();

        foreach (var row in rows)
        {
            row.PropertyChanged -= OnRowPropertyChanged;
            _files.Remove(row);
        }
        
        RefreshSelectedCount();
        
        FilesChanged?.Invoke(this, EventArgs.Empty);
    }

    public void SelectAll()
    {
        foreach (var row in _files)
        {
            row.IsSelected = true;
        }
    }

    public void DeselectAll()
    {
        foreach (var row in _files)
        {
            row.IsSelected = false;
        }
    }

    public void Update(PreviewResult preview)
    {
        var rows = _files.ToDictionary(x => x.OriginalPath, PathComparison.Comparer);
        
        foreach (var item in preview.Items)
        {
            if (!rows.TryGetValue(item.OriginalPath, out var row))
            {
                continue;
            }
            
            row.NewPath = item.NewPath;
            
            row.RowStatus = item.Status switch
            {
                RenameStatus.Failed => RowStatus.Failed,
                RenameStatus.Skipped => RowStatus.Skipped,
                RenameStatus.Success => RowStatus.Success,
                _ => RowStatus.Pending
            };

            row.ErrorMessage = item.RuleError?.Message;
            row.FailedRule = item.Status == RenameStatus.Failed ? item.RuleName : null;
            row.IsConflict = item.IsConflict;
        }

        // FilesChanged is not raised here on purpose: Update only refreshes the
        // preview of the already known files, it does not change the file list.
        // Raising it would send the notification straight back into the preview
        // that produced this result and loop until the stack overflows.
    }
    private void RefreshSelectedCount()
    {
        SelectedCount = _files.Count(f => f.IsSelected);
    }

    private void OnRowPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(FileRowViewModel.IsSelected))
        {
            RefreshSelectedCount();
        }
    }

    public void Dispose()
    {
        foreach (var row in _files)
        {
            row.PropertyChanged -= OnRowPropertyChanged;
        }
    }
}
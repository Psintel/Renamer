using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Windows.Input;
using Renamer.App.Commands;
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
        SortByCommand = new RelayCommand<string>(SortBy);
    }
    private int _selectedCount;
    public int SelectedCount
    {
        get => _selectedCount;
        private set => SetField(ref _selectedCount, value);
    }

    private FileRowViewModel? _selectedFile;
    public FileRowViewModel? SelectedFile
    {
        get => _selectedFile;
        set => SetField(ref _selectedFile, value);
    }

    /// <summary>
    /// The column the list is sorted by and the direction of the sorting.
    /// </summary>
    private SortState _sortState = new(null, false);
    public SortState SortState
    {
        get => _sortState;
        private set => SetField(ref _sortState, value);
    }

    /// <summary>
    /// Sorts the list by the column with the given key. Clicking the header of the column
    /// the list is already sorted by reverses the direction, clicking the header of another
    /// column starts sorting from the beginning.
    /// </summary>
    public ICommand SortByCommand { get; }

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

        // The new file has to be put into the position it belongs to.
        ApplySort();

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

        // The order of the list can depend on the preview, so the list is sorted again.
        ApplySort();

        // FilesChanged is not raised here on purpose: Update only refreshes the
        // preview of the already known files, it does not change the file list.
        // Raising it would send the notification straight back into the preview
        // that produced this result and loop until the stack overflows.
    }
    private void RefreshSelectedCount()
    {
        SelectedCount = _files.Count(f => f.IsSelected);
    }

    private void SortBy(string? column)
    {
        if (string.IsNullOrEmpty(column))
        {
            return;
        }

        var descending = SortState.Column == column && !SortState.Descending;

        SortState = new SortState(column, descending);

        ApplySort();
    }

    private void ApplySort()
    {
        var comparison = CreateComparison();

        if (comparison is null)
        {
            return;
        }

        // The rows are moved instead of the collection being replaced, so the selection
        // of the table and the state of the rows are kept.
        var sorted = _files
            .OrderBy(f => f, Comparer<FileRowViewModel>.Create(comparison))
            .ToList();

        for (var i = 0; i < sorted.Count; i++)
        {
            var current = _files.IndexOf(sorted[i]);

            if (current != i)
            {
                _files.Move(current, i);
            }
        }
    }

    private Comparison<FileRowViewModel>? CreateComparison()
    {
        Comparison<FileRowViewModel>? ascending = SortState.Column switch
        {
            SortColumns.OriginalPath => (a, b) => PathComparison.Comparer.Compare(a.OriginalPath, b.OriginalPath),
            SortColumns.NewPath => (a, b) => PathComparison.Comparer.Compare(a.NewPath, b.NewPath),
            SortColumns.RowStatus => (a, b) => a.RowStatus.CompareTo(b.RowStatus),
            SortColumns.ErrorDescription => (a, b) => CompareNullsLast(a.ErrorMessage, b.ErrorMessage),
            _ => null
        };

        if (ascending is null)
        {
            return null;
        }

        return SortState.Descending
            ? (a, b) => ascending(b, a)
            : ascending;
    }

    private static int CompareNullsLast(string? x, string? y)
    {
        return (x is null, y is null) switch
        {
            (true, true) => 0,
            (true, false) => 1,
            (false, true) => -1,
            _ => PathComparison.Comparer.Compare(x, y)
        };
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

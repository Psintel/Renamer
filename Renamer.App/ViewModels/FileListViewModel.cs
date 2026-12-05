using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using CommunityToolkit.Mvvm.Input;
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
    
    private string? _sortColumn;
    public string? SortColumn
    {
        get => _sortColumn;
        private set { if (SetField(ref _sortColumn, value)) OnPropertyChanged(nameof(SortState)); }
    }

    private bool _sortDescending;
    public bool SortDescending
    {
        get => _sortDescending;
        private set { if (SetField(ref _sortDescending, value)) OnPropertyChanged(nameof(SortState)); }
    }
    
    public string SortState => $"{SortColumn}:{SortDescending}";

    public IRelayCommand<string> SortByCommand { get; }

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
        
        ApplySort();
        
    }
    

    private void SortBy(string? column)
    {
        if (column is null)
        {
            return;
        }

        if (SortColumn == column)
        {
            SortDescending = !SortDescending;
        }
        else
        {
            SortColumn = column;
            SortDescending = false; 
        }

        ApplySort();
    }

    private Comparison<FileRowViewModel>? CreateComparison()
    {
        if (SortColumn is null)
        {
            return null;
        }

        Comparison<FileRowViewModel>? ascending = SortColumn switch
        {
            SortColumns.OriginalPath => (a, b) => string.Compare(a.OriginalPath, b.OriginalPath, PathComparison.Mode),
            SortColumns.NewPath      => (a, b) => string.Compare(a.NewPath, b.NewPath, PathComparison.Mode),
            SortColumns.RowStatus    => (a, b) => a.RowStatus.CompareTo(b.RowStatus),
            SortColumns.ErrorMessage => (a, b) => CompareNullsLast(a.ErrorMessage, b.ErrorMessage),
            _ => null
        };

        if (ascending is null)
        {
            return null;
        }

        return SortDescending
            ? (a, b) => ascending(b, a)
            : ascending;
    }
        
    private static int CompareNullsLast(string? x, string? y)
        => (x is null, y is null) switch
        {
            (true, true)   => 0,
            (true, false)  => 1,
            (false, true)  => -1,
            _              => string.Compare(x, y, PathComparison.Mode)
        };

    private void ApplySort()
    {
        var comparison = CreateComparison();
        if (comparison is null)
        {
            return;
        }
        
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
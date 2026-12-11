using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Windows.Input;
using Avalonia.Collections;
using Renamer.App.Commands;
using Renamer.App.Models;
using Renamer.Application.Enums;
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

    public IList SelectedItems { get; } = new AvaloniaList<object>();

    private int _includedCount;
    public int IncludedCount
    {
        get => _includedCount;
        private set => SetField(ref _includedCount, value);
    }

    private FileRowViewModel? _selectedFile;
    public FileRowViewModel? SelectedFile
    {
        get => _selectedFile;
        set => SetField(ref _selectedFile, value);
    }

    private SortState _sortState = new(null, false);
    public SortState SortState
    {
        get => _sortState;
        private set => SetField(ref _sortState, value);
    }

    public ICommand SortByCommand { get; }

    public void AddFiles(IEnumerable<string> paths)
    {
        paths
            .Select(TryGetFullPath)
            .Where(x => x is not null)
            .Select(x => x!)
            .Except(_files.Select(x => x.OriginalPath), PathComparison.Comparer)
            .ToList()
            .ForEach(x =>
            {
                var row = new FileRowViewModel(x);
                row.PropertyChanged += OnRowPropertyChanged;
                _files.Add(row);
            });
        ApplySort();
        RefreshIncludedCount();
        FilesChanged?.Invoke(this, EventArgs.Empty);
    }

    private static string? TryGetFullPath(string path)
    {
        try
        {
            return Path.GetFullPath(path);
        }
        catch (Exception ex) when (
            ex is ArgumentException
            or NotSupportedException
            or PathTooLongException)
        {
            return null;
        }
    }

    public void DeleteSelected()
    {
        var rows = SelectedItems
            .OfType<FileRowViewModel>()
            .ToList();

        foreach (var row in rows)
        {
            row.PropertyChanged -= OnRowPropertyChanged;
            _files.Remove(row);
        }

        SelectedItems.Clear();

        RefreshIncludedCount();

        FilesChanged?.Invoke(this, EventArgs.Empty);
    }

    public void Update(PreviewResult preview)
    {
        var rows = _files.ToDictionary(x => x.OriginalPath, PathComparison.Comparer);

        var previewed = preview.Items
            .Select(x => x.OriginalPath)
            .ToHashSet(PathComparison.Comparer);

        foreach (var row in _files)
        {
            if (previewed.Contains(row.OriginalPath))
                continue;

            SetState(row, row.IsSelected ? RowStatus.Pending : RowStatus.NotIncluded);
        }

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
                RenameStatus.Success when item.Conflict != ConflictKind.None => RowStatus.Conflict,
                RenameStatus.Success => RowStatus.Success,
                _ => RowStatus.Pending,
            };

            row.ErrorMessage = item.RuleError?.Message;
            row.RuleErrorCode = item.RuleError?.Code;
            row.FailedRule = item.Status == RenameStatus.Failed ? item.RuleName : null;
            row.Conflict = item.Conflict;
        }

        ApplySort();
    }

    public void UpdateExecution(ExecutionResult result)
    {
        var byPath = result.Items.ToDictionary(x => x.OriginalPath, PathComparison.Comparer);

        foreach (var row in _files)
        {
            if (!byPath.TryGetValue(row.OriginalPath, out var item))
                continue;

            row.OriginalPath = item.CurrentPath;
            row.NewPath = item.CurrentPath;

            row.RowStatus = item.Status switch
            {
                ExecutionStatus.Renamed => RowStatus.Success,
                ExecutionStatus.Failed => RowStatus.Failed,
                ExecutionStatus.Skipped => RowStatus.Skipped,
                _ => row.RowStatus,
            };

            row.ErrorMessage = item.ErrorMessage;
            row.RuleErrorCode = null;
            row.FailedRule = null;
            row.Conflict = ConflictKind.None;
        }

        ApplySort();
    }

    public void SkipConflicts(IReadOnlySet<string> paths)
    {
        foreach (var row in _files)
        {
            if (!paths.Contains(row.OriginalPath))
                continue;

            row.NewPath = row.OriginalPath;
            row.RowStatus = RowStatus.Skipped;
            row.ErrorMessage = "The file was not renamed because of the conflict.";
            row.RuleErrorCode = null;
            row.FailedRule = null;
        }
    }

    public IReadOnlyList<string> GetIncludedPaths()
        => _files
            .Where(x => x.IsSelected)
            .Select(x => x.OriginalPath)
            .ToList();

    private static void SetState(FileRowViewModel row, RowStatus status)
    {
        row.NewPath = row.OriginalPath;
        row.RowStatus = status;
        row.ErrorMessage = null;
        row.RuleErrorCode = null;
        row.FailedRule = null;
        row.Conflict = ConflictKind.None;
    }

    private void RefreshIncludedCount()
    {
        IncludedCount = _files.Count(f => f.IsSelected);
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

        var sorted = _files.OrderBy(f => f, Comparer<FileRowViewModel>.Create(comparison)).ToList();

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
            SortColumns.Name => (a, b) =>
                PathComparison.Comparer.Compare(a.OriginalName, b.OriginalName),
            SortColumns.NewName => (a, b) =>
                PathComparison.Comparer.Compare(a.NewName, b.NewName),
            SortColumns.Folder => (a, b) =>
                PathComparison.Comparer.Compare(a.Directory, b.Directory),
            SortColumns.RowStatus => (a, b) => a.RowStatus.CompareTo(b.RowStatus),
            SortColumns.ErrorDescription => (a, b) =>
                CompareNullsLast(a.ErrorDescription, b.ErrorDescription),
            _ => null,
        };

        if (ascending is null)
        {
            return null;
        }

        return SortState.Descending ? (a, b) => ascending(b, a) : ascending;
    }

    private static int CompareNullsLast(string? x, string? y)
    {
        return (x is null, y is null) switch
        {
            (true, true) => 0,
            (true, false) => 1,
            (false, true) => -1,
            _ => PathComparison.Comparer.Compare(x, y),
        };
    }

    private void OnRowPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(FileRowViewModel.IsSelected))
            return;

        var row = (FileRowViewModel)sender!;

        SetState(row, row.IsSelected ? RowStatus.Pending : RowStatus.NotIncluded);

        RefreshIncludedCount();

        FilesChanged?.Invoke(this, EventArgs.Empty);
    }

    public void Dispose()
    {
        foreach (var row in _files)
        {
            row.PropertyChanged -= OnRowPropertyChanged;
        }
    }
}

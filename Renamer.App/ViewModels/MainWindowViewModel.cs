using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using Avalonia.Styling;
using Renamer.App.Commands;
using Renamer.App.Interfaces;
using Renamer.App.Services;
using Renamer.Application.DTOs;
using Renamer.Application.Enums;
using Renamer.Application.Interfaces;
using Renamer.Application.Models;
using Renamer.Application.Services;
using Renamer.Infrastructure.FileSystem;
using AvaloniaApplication = Avalonia.Application;

namespace Renamer.App.ViewModels;

public class MainWindowViewModel : ViewModelBase
{
    private readonly IRenameService _renameService;
    private readonly IFileDialogService _fileDialogService;
    private readonly IPreviewScheduler _previewScheduler;
    private readonly IErrorNotifier _errorNotifier;
    private readonly IDialogService _dialogService;
    private readonly IFileEnumerator _fileEnumerator;

    private bool _isPreviewing;

    public FileListViewModel FileList { get; } = new();

    /// <summary>
    /// The rules of the rename: the table of the main window shows them, the window of
    /// the rules changes them.
    /// </summary>
    public RuleListViewModel RuleList { get; } = new();

    public ICommand AddFileCommand => _addFileCommand;
    public ICommand AddFolderCommand => _addFolderCommand;
    public ICommand RemoveFilesCommand => _removeFilesCommand;
    public ICommand MoveRuleUpCommand => _moveRuleUpCommand;
    public ICommand MoveRuleDownCommand => _moveRuleDownCommand;
    public ICommand DeleteRuleCommand => _deleteRuleCommand;
    public ICommand ExecuteCommand => _executeCommand;
    public ICommand ToggleThemeCommand { get; }

    private readonly RelayCommandAsync _addFileCommand;
    private readonly RelayCommandAsync _addFolderCommand;
    private readonly RelayCommand _removeFilesCommand;
    private readonly RelayCommand _moveRuleUpCommand;
    private readonly RelayCommand _moveRuleDownCommand;
    private readonly RelayCommand _deleteRuleCommand;
    private readonly RelayCommandAsync _executeCommand;

    private bool _isBusy;
    public bool IsBusy
    {
        get => _isBusy;
        private set
        {
            if (SetField(ref _isBusy, value))
                RaiseCommandsChanged();
        }
    }

    private string? _lastSummary;
    public string? LastSummary
    {
        get => _lastSummary;
        private set
        {
            if (SetField(ref _lastSummary, value))
                OnPropertyChanged(nameof(HasSummary));
        }
    }

    public bool HasSummary => LastSummary is not null;

    private bool _isDarkTheme;

    public bool IsDarkTheme
    {
        get => _isDarkTheme;
        private set
        {
            if (SetField(ref _isDarkTheme, value))
                OnPropertyChanged(nameof(ThemeName));
        }
    }

    /// <summary>
    /// The name of the theme of the window: the light one or the dark one.
    /// </summary>
    public string ThemeName => IsDarkTheme ? "Dark" : "Light";

    public MainWindowViewModel(
        IRenameService renameService,
        IFileDialogService fileDialogService,
        IPreviewScheduler? previewScheduler = null,
        IErrorNotifier? errorNotifier = null,
        IDialogService? dialogService = null,
        IFileEnumerator? fileEnumerator = null)
    {
        _renameService = renameService;
        _fileDialogService = fileDialogService;
        _previewScheduler = previewScheduler ?? new DispatcherPreviewScheduler();
        _errorNotifier = errorNotifier ?? new ErrorNotifier();
        _dialogService = dialogService ?? new NoDialogService();
        _fileEnumerator = fileEnumerator ?? new FileEnumerator(new PhysicalFileSystem());

        _addFileCommand = new RelayCommandAsync(AddFile, _errorNotifier, () => !IsBusy);
        _addFolderCommand = new RelayCommandAsync(AddFolder, _errorNotifier, () => !IsBusy);
        _removeFilesCommand = new RelayCommand(RemoveFiles, () => !IsBusy);
        _moveRuleUpCommand = new RelayCommand(MoveRuleUp, () => !IsBusy);
        _moveRuleDownCommand = new RelayCommand(MoveRuleDown, () => !IsBusy);
        _deleteRuleCommand = new RelayCommand(DeleteRule, () => !IsBusy);
        _executeCommand = new RelayCommandAsync(ExecuteRename, _errorNotifier, () => !IsBusy);
        ToggleThemeCommand = new RelayCommand(ToggleTheme);

        RuleList.RulesChanged += (_,_) => PreviewFiles();
        FileList.FilesChanged += (_,_) => PreviewFiles();

        _errorNotifier.ErrorNotified += (_, notification) =>
        {
            LastError = notification.Message;
            LastErrorDetails = notification.Exception?.ToString();
        };
    }

    private string? _lastError;
    public string? LastError
    {
        get => _lastError;
        private set
        {
            if (SetField(ref _lastError, value))
                OnPropertyChanged(nameof(HasError));
        }
    }

    private string? _lastErrorDetails;
    public string? LastErrorDetails
    {
        get => _lastErrorDetails;
        private set => SetField(ref _lastErrorDetails, value);
    }

    public bool HasError => LastError is not null;

    private void RaiseCommandsChanged()
    {
        _addFileCommand.RaiseCanExecuteChanged();
        _addFolderCommand.RaiseCanExecuteChanged();
        _removeFilesCommand.RaiseCanExecuteChanged();
        _moveRuleUpCommand.RaiseCanExecuteChanged();
        _moveRuleDownCommand.RaiseCanExecuteChanged();
        _deleteRuleCommand.RaiseCanExecuteChanged();
        _executeCommand.RaiseCanExecuteChanged();
    }

    private void PreviewFiles()
    {
        _previewScheduler.Schedule(RunPreview);
    }

    private void RunPreview()
    {
        if (_isPreviewing)
            return;

        _isPreviewing = true;

        try
        {
            var result = _renameService.Preview(CreateRequest());

            FileList.Update(result);
        }
        catch (Exception ex)
        {
            _errorNotifier.Notify(UserError.GetMessage(ex, "The preview failed."), ex);
        }
        finally
        {
            _isPreviewing = false;
        }
    }

    private RenameRequest CreateRequest(IReadOnlySet<string>? excluded = null)
        => new RenameRequest
        {
            FilePaths = FileList.GetIncludedPaths()
                .Where(x => excluded is null || !excluded.Contains(x))
                .ToList(),
            Rules = GetRules(),
        };

    private async Task ExecuteRename()
    {
        if (_isBusy)
            return;

        IsBusy = true;

        await Task.Yield();

        try
        {
            var preview = _renameService.Preview(CreateRequest());

            FileList.Update(preview);

            var conflicts = preview.Items
                .Where(x => x.Conflict != ConflictKind.None)
                .Select(x => x.OriginalPath)
                .ToHashSet(PathComparison.Comparer);

            if (conflicts.Count > 0)
            {
                var proceed = await _dialogService.ShowConflictsAsync(GetConflictPaths(preview));

                if (!proceed)
                    return;

                FileList.SkipConflicts(conflicts);
            }

            var result = _renameService.Execute(CreateRequest(conflicts));

            FileList.UpdateExecution(result);

            var summary = $"Renamed: {result.RenamedCount}, skipped: {result.SkippedCount}, failed: {result.FailedCount}.";

            if (conflicts.Count > 0)
                summary += $" Conflicts skipped: {conflicts.Count}.";

            LastSummary = summary;
        }
        finally
        {
            IsBusy = false;
        }
    }

    private static IReadOnlyList<string> GetConflictPaths(PreviewResult preview)
        => preview.Items
            .Where(x => x.Conflict != ConflictKind.None)
            .Select(x => $"{x.OriginalPath} -> {x.NewPath} ({DescribeConflict(x.Conflict)})")
            .ToList();

    private static string DescribeConflict(ConflictKind conflict)
        => conflict == ConflictKind.Internal
            ? "another file targets the same name"
            : "a file already exists";

    private async Task AddFile()
    {
        var files = await _fileDialogService.OpenFilesAsync();

        AddPaths(files);
    }

    private async Task AddFolder()
    {
        var folder = await _fileDialogService.OpenFolderAsync();

        if (folder is null)
            return;

        AddPaths([folder]);
    }

    public void AddDropped(IEnumerable<string> paths)
    {
        AddPaths(paths);
    }

    private void AddPaths(IEnumerable<string> paths)
    {
        try
        {
            FileList.AddFiles(_fileEnumerator.Enumerate(paths));
        }
        catch (Exception ex)
        {
            _errorNotifier.Notify(UserError.GetMessage(ex, "The files could not be read."), ex);
        }
    }

    private void RemoveFiles()
    {
        FileList.DeleteSelected();
    }

    private void ToggleTheme()
    {
        var application = AvaloniaApplication.Current;

        if (application is null)
            return;

        var isDark = application.ActualThemeVariant == ThemeVariant.Dark;

        application.RequestedThemeVariant = isDark ? ThemeVariant.Light : ThemeVariant.Dark;

        IsDarkTheme = !isDark;
    }
    
    /// <summary>
    /// The rules of the rename for the pipeline.
    /// </summary>
    public IReadOnlyList<RuleDto> GetRules()
    {
        return RuleList.GetRules();
    }

    /// <summary>
    /// Replaces the rules of the rename with the rules of the window of the rules.
    /// </summary>
    public void SetRules(IEnumerable<RuleDto> rules)
    {
        RuleList.SetRules(rules);
    }

    /// <summary>
    /// Adds one rule to the rename.
    /// </summary>
    public void AddRule(RuleDto ruleDto)
    {
        RuleList.Add(ruleDto);
    }

    private void MoveRuleUp()
    {
        var rule = RuleList.SelectedRule;

        if (rule is null)
            return;

        RuleList.MoveUp(rule);
    }

    private void MoveRuleDown()
    {
        var rule = RuleList.SelectedRule;

        if (rule is null)
            return;

        RuleList.MoveDown(rule);
    }

    private void DeleteRule()
    {
        RuleList.DeleteSelected();
    }

    private sealed class NoDialogService : IDialogService
    {
        public Task<bool> ShowConflictsAsync(IReadOnlyList<string> paths)
            => Task.FromResult(false);
    }
}

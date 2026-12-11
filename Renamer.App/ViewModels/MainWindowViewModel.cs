using System;
using System.Threading.Tasks;
using System.Windows.Input;
using Renamer.App.Commands;
using Renamer.App.Interfaces;
using Renamer.App.Services;
using Renamer.Application.DTOs;
using Renamer.Application.Interfaces;
using Renamer.Application.Models;

namespace Renamer.App.ViewModels;

public class MainWindowViewModel : ViewModelBase
{
    private readonly IRenameService _renameService;
    private readonly IFileDialogService _fileDialogService;
    private readonly IPreviewScheduler _previewScheduler;
    private readonly IErrorNotifier _errorNotifier;

    private bool _isPreviewing;

    public FileListViewModel FileList { get; } = new();
    public RuleListViewModel RuleList { get; } = new();
    
    public ICommand AddFileCommand { get; }
    public ICommand RemoveFilesCommand { get; }
    public ICommand PreviewCommand { get; }
    public ICommand MoveRuleUpCommand { get; }
    public ICommand MoveRuleDownCommand { get; }
    public ICommand DeleteRuleCommand { get; }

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

    public MainWindowViewModel(
        IRenameService renameService,
        IFileDialogService fileDialogService,
        IPreviewScheduler? previewScheduler = null,
        IErrorNotifier? errorNotifier = null)
    {
        _renameService = renameService;
        _fileDialogService = fileDialogService;
        _previewScheduler = previewScheduler ?? new DispatcherPreviewScheduler();
        _errorNotifier = errorNotifier ?? new ErrorNotifier();

        AddFileCommand = new RelayCommandAsync(AddFile, _errorNotifier);
        RemoveFilesCommand = new RelayCommand(RemoveFiles);
        PreviewCommand = new RelayCommand(PreviewFiles);
        MoveRuleUpCommand = new RelayCommand(MoveRuleUp);
        MoveRuleDownCommand = new RelayCommand(MoveRuleDown);
        DeleteRuleCommand = new RelayCommand(DeleteRule);

        RuleList.RulesChanged += (_,_) => PreviewFiles();
        FileList.FilesChanged += (_,_) => PreviewFiles();

        _errorNotifier.ErrorNotified += (_, notification) =>
        {
            LastError = notification.Message;
            LastErrorDetails = notification.Exception?.ToString();
        };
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

    private RenameRequest CreateRequest()
        => new RenameRequest
        {
            FilePaths = FileList.GetIncludedPaths(),
            Rules = RuleList.GetRules(),
        };
    private async Task AddFile()
    {
        var files = await _fileDialogService.OpenFilesAsync();

        FileList.AddFiles(files);
    }

    private void RemoveFiles()
    {
        FileList.DeleteSelected();
    }
    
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

    public void UpdateRule(RuleRowViewModel row, RuleDto rule)
    {
        RuleList.UpdateRule(row, rule);
    }
}

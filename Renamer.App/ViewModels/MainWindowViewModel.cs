using System.Linq;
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

    private bool _isPreviewing;

    public FileListViewModel FileList { get; } = new();
    public RuleListViewModel RuleList { get; } = new();
    
    public ICommand AddFileCommand { get; }
    public ICommand RemoveFilesCommand { get; }
    public ICommand PreviewCommand { get; }
    public ICommand MoveRuleUpCommand { get; }
    public ICommand MoveRuleDownCommand { get; }
    public ICommand DeleteRuleCommand { get; }
    
    public MainWindowViewModel(
        IRenameService renameService,
        IFileDialogService fileDialogService,
        IPreviewScheduler? previewScheduler = null)
    {
        _renameService = renameService;
        _fileDialogService = fileDialogService;
        _previewScheduler = previewScheduler ?? new DispatcherPreviewScheduler();

        AddFileCommand = new RelayCommandAsync(AddFile);
        RemoveFilesCommand = new RelayCommand(RemoveFiles);
        PreviewCommand = new RelayCommand(PreviewFiles);
        MoveRuleUpCommand = new RelayCommand(MoveRuleUp);
        MoveRuleDownCommand = new RelayCommand(MoveRuleDown);
        DeleteRuleCommand = new RelayCommand(DeleteRule);

        RuleList.RulesChanged += (_,_) => PreviewFiles();
        FileList.FilesChanged += (_,_) => PreviewFiles();
    }

    /// <summary>
    /// The preview of the files is scheduled: a burst of changes of the lists costs one
    /// preview instead of one preview per change.
    /// </summary>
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
            var request = new RenameRequest
            {
                FilePaths = FileList.Files.Select(f => f.OriginalPath).ToList(),
                Rules = RuleList.GetRules()
            };

            var result = _renameService.Preview(request);

            FileList.Update(result);
        }
        finally
        {
            _isPreviewing = false;
        }
    }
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
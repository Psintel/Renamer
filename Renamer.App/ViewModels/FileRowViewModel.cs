using System.ComponentModel;
using Renamer.App.Models;

namespace Renamer.App.ViewModels;

public class FileRowViewModel : ViewModelBase, INotifyPropertyChanged
{
    public FileRowViewModel(string originalPath)
    {
        OriginalPath = originalPath;
        NewPath = originalPath;
    }
    public string OriginalPath { get; }
    
    private string _newPath = string.Empty;
    public string NewPath
    {
        get => _newPath;
        set => SetField(ref _newPath, value);
    }

    private bool _isSelected = true;
    public bool IsSelected
    {
        get => _isSelected;
        set => SetField(ref _isSelected, value);
    }

    private RowStatus _status = RowStatus.Pending;
    public RowStatus RowStatus
    {
        get => _status;
        set => SetField(ref _status, value);
    }
    
    private string? _errorMessage;
    public string? ErrorMessage
    {
        get => _errorMessage;
        set
        {
            if (SetField(ref _errorMessage, value))
            {
                OnPropertyChanged(nameof(ErrorDescription));
            }
        }
    }
    
    private string? _failedRule;
    public string? FailedRule
    {
        get => _failedRule;
        set
        {
            if (SetField(ref _failedRule, value))
            {
                OnPropertyChanged(nameof(ErrorDescription));
            }
        }
    }

    private bool? _isConflict;

    public bool? IsConflict
    {
        get => _isConflict;
        set => SetField(ref _isConflict, value);
    }
    public string? ErrorDescription
    {
        get
        {
            if (ErrorMessage is null)
                return null;

            return FailedRule is null
                ? ErrorMessage
                : $"{FailedRule}: {ErrorMessage}";
        }
    }
}
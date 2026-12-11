using System.ComponentModel;
using Renamer.App.Models;
using Renamer.Application.Enums;
using Renamer.Domain.Enums;

namespace Renamer.App.ViewModels;

public class FileRowViewModel : ViewModelBase, INotifyPropertyChanged
{
    private string _originalPath;

    public FileRowViewModel(string originalPath)
    {
        _originalPath = originalPath;
        NewPath = originalPath;
    }

    public string OriginalPath
    {
        get => _originalPath;
        set => SetField(ref _originalPath, value);
    }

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
        set
        {
            if (SetField(ref _status, value))
            {
                OnPropertyChanged(nameof(IsConflicted));
                OnPropertyChanged(nameof(IsFailed));
                OnPropertyChanged(nameof(IsSkipped));
            }
        }
    }

    public bool IsConflicted => _status == RowStatus.Conflict;

    public bool IsFailed => _status == RowStatus.Failed;

    public bool IsSkipped => _status == RowStatus.Skipped;

    private RuleErrorCode? _ruleErrorCode;
    public RuleErrorCode? RuleErrorCode
    {
        get => _ruleErrorCode;
        set => SetField(ref _ruleErrorCode, value);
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

    private ConflictKind _conflict;

    public ConflictKind Conflict
    {
        get => _conflict;
        set
        {
            if (SetField(ref _conflict, value))
            {
                OnPropertyChanged(nameof(ErrorDescription));
            }
        }
    }

    public string? ErrorDescription
    {
        get
        {
            var conflict = Conflict switch
            {
                ConflictKind.External => "File already exists",
                ConflictKind.Internal => "Another file targets the same name",
                _ => null
            };

            if (ErrorMessage is null)
            {
                return conflict;
            }

            var ruleError = FailedRule is null ? ErrorMessage : $"{FailedRule}: {ErrorMessage}";

            return conflict is null ? ruleError : $"{ruleError}; {conflict}";
        }
    }
}

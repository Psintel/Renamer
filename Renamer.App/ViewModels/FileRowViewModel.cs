using System.ComponentModel;
using System.IO;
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
        set
        {
            if (SetField(ref _originalPath, value))
            {
                OnPropertyChanged(nameof(OriginalName));
                OnPropertyChanged(nameof(Directory));
            }
        }
    }

    private string _newPath = string.Empty;
    public string NewPath
    {
        get => _newPath;
        set
        {
            if (SetField(ref _newPath, value))
                OnPropertyChanged(nameof(NewName));
        }
    }

    /// <summary>
    /// The name of the file: it is the only part of the path that the rules change.
    /// </summary>
    public string OriginalName => Path.GetFileName(OriginalPath);

    /// <summary>
    /// The name that the file will have after the rename.
    /// </summary>
    public string NewName => Path.GetFileName(NewPath);

    /// <summary>
    /// The folder of the file: it never changes, the rules work with the name only.
    /// </summary>
    public string Directory => Path.GetDirectoryName(OriginalPath) ?? string.Empty;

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

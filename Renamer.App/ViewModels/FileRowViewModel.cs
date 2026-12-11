using System.ComponentModel;
using Renamer.App.Models;
using Renamer.Application.Enums;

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

    /// <summary>
    /// The text of the "Error" column of the table: the error of the rule and the conflict
    /// of the name of the file.
    /// </summary>
    public string? ErrorDescription
    {
        get
        {
            // The conflict is checked first: a conflict is not an error of a rule, so the
            // message of the rule can be empty while the file cannot be renamed.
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

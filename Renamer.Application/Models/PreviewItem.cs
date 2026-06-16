using Renamer.Domain.Enums;

namespace Renamer.Application.Models;

public class PreviewItem
{
    public string OriginalPath { get; }
    public string NewPath { get; }
    public bool IsFailed { get; set; }
    public bool HasErrors { get; }
    public string RuleName { get; }
    public RuleErrorCode Code { get; }
    public string? Message { get; }
    public bool IsConflict { get; set; }


    public PreviewItem(
        string originalPath,
        string newPath,
        string ruleName,
        RuleErrorCode code,
        string message = null,
        bool isFailed = false,
        bool hasErrors = false,
        bool isConflict = false)
    {
        OriginalPath = originalPath;
        NewPath = newPath;
        RuleName = ruleName;
        Code = code;
        Message = message;
        IsFailed = isFailed;
        HasErrors = hasErrors;
        IsConflict = isConflict;
    }
}
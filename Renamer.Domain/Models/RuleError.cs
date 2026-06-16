using Renamer.Domain.Enums;

namespace Renamer.Domain.Models;

public class RuleError
{
    public string RuleName { get; }
    public RuleErrorCode Code { get; }
    public string Message { get; }

    public RuleError(
        string ruleName,
        RuleErrorCode code,
        string message)
    {
        RuleName = ruleName;
        Code = code;
        Message = message;
    }
}
using Renamer.Domain.Enums;

namespace Renamer.Domain.Models;

public class RuleError
{
    public RuleErrorCode Code { get; }
    public string Message { get; }

    public RuleError(
        RuleErrorCode code,
        string message)
    {
        Code = code;
        Message = message;
    }
}
using Renamer.Domain.Enums;

namespace Renamer.Domain.Models;

public class RenameResult
{
    public RenamingFile Original { get; }
    public RenamingFile Final { get; }
    public RuleResult RuleResult { get; }

    public RenameResult(
        RenamingFile original,
        RenamingFile final,
        RuleResult ruleResult)
    {
        Original = original;
        Final = final;
        RuleResult = ruleResult;
    }
}
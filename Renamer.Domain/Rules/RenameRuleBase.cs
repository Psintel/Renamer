using Renamer.Domain.Models;

namespace Renamer.Domain.Rules;

public abstract class RenameRuleBase : IRenameRule
{
    public abstract string Name { get; }
    public bool IsEnabled { get; set; } = true;

    public RuleResult Apply(RenamingFile file)
    {
        if (!IsEnabled)
        {
            return RuleResult.Skipped(file,  Name);
        }

        return ApplyInternal(file);
    }

    protected abstract RuleResult ApplyInternal(RenamingFile file);
}
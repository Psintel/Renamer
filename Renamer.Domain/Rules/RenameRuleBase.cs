using Renamer.Domain.Models;

namespace Renamer.Domain.Rules;

public abstract class RenameRuleBase : IRenameRule
{
    public abstract string Name { get; }
    public RuleResult Apply(RenamingFile file)
    {
        return ApplyInternal(file);
    }

    protected abstract RuleResult ApplyInternal(RenamingFile file);
}
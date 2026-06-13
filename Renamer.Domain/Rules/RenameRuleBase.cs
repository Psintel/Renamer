using Renamer.Domain.Models;

namespace Renamer.Domain.Rules;

public abstract class RenameRuleBase : IRenameRule
{
    public abstract string Name { get; }
    public bool IsEnabled { get; set; } = true;

    public RuleResult Apply(RenamingFile file)
    {
        if (!IsEnabled)
            return RuleResult.Skipped(file);

        try
        {
            return ApplyInternal(file);
        }
        catch (Exception e)
        {
            return RuleResult.Failed(file, e.Message);
        }
    }

    protected abstract RuleResult ApplyInternal(RenamingFile file);
}
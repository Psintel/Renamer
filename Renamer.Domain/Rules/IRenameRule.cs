using Renamer.Domain.Models;

namespace Renamer.Domain.Rules;

public interface IRenameRule
{
    string Name { get; }
    RuleResult Apply(RenamingFile file);
}

using Renamer.App.Services.RuleDescriptions;
using Renamer.Domain.Rules;
using Renamer.Domain.Rules.ExcludeRule;

namespace Renamer.App.ViewModels.RuleViewModels.Kinds;

public class ExcludeRuleKind : IRuleKind
{
    public string Key => "exclude";
    public string Title => "Exclude";
    public string Summary => "Removes a pattern from the name";

    public IRuleOptions CreateOptions() => new ExcludeRuleOptions();

    public IRuleEditorViewModel CreateEditor(IRuleOptions options)
        => new ExcludeRuleEditorViewModel((ExcludeRuleOptions)options);

    public string Describe(IRuleOptions options)
        => ExcludeRuleDescription.Format((ExcludeRuleOptions)options);
}

using Renamer.App.Services.RuleDescriptions;
using Renamer.Domain.Rules;
using Renamer.Domain.Rules.ReplaceRule;

namespace Renamer.App.ViewModels.RuleViewModels.Kinds;

public class ReplaceRuleKind : IRuleKind
{
    public string Key => "replace";
    public string Title => "Replace";
    public string Summary => "Replaces a text in the name";

    public IRuleOptions CreateOptions() => new ReplaceRuleOptions();

    public IRuleEditorViewModel CreateEditor(IRuleOptions options)
        => new ReplaceRuleEditorViewModel((ReplaceRuleOptions)options);

    public string Describe(IRuleOptions options)
        => ReplaceRuleDescription.Format((ReplaceRuleOptions)options);
}

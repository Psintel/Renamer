using Renamer.App.Services.RuleDescriptions;
using Renamer.Domain.Rules;
using Renamer.Domain.Rules.TrimRule;

namespace Renamer.App.ViewModels.RuleViewModels.Kinds;

public class TrimRuleKind : IRuleKind
{
    public string Key => "trim";
    public string Title => "Trim";
    public string Summary => "Cleans up spaces, emojis and diacritics";

    public IRuleOptions CreateOptions() => new TrimRuleOptions();

    public IRuleEditorViewModel CreateEditor(IRuleOptions options)
        => new TrimRuleEditorViewModel((TrimRuleOptions)options);

    public string Describe(IRuleOptions options)
        => TrimRuleDescription.Format((TrimRuleOptions)options);
}

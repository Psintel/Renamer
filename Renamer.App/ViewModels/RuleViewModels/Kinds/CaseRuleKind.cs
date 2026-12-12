using Renamer.App.Services.RuleDescriptions;
using Renamer.Domain.Rules;
using Renamer.Domain.Rules.CaseRule;

namespace Renamer.App.ViewModels.RuleViewModels.Kinds;

public class CaseRuleKind : IRuleKind
{
    public string Key => "case";
    public string Title => "Case";
    public string Summary => "Changes the case of the name";

    public IRuleOptions CreateOptions() => new CaseRuleOptions();

    public IRuleEditorViewModel CreateEditor(IRuleOptions options)
        => new CaseRuleEditorViewModel((CaseRuleOptions)options);

    public string Describe(IRuleOptions options)
        => CaseRuleDescription.Format((CaseRuleOptions)options);
}

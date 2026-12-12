using Renamer.App.Services.RuleDescriptions;
using Renamer.Domain.Rules;
using Renamer.Domain.Rules.RemoveRule;

namespace Renamer.App.ViewModels.RuleViewModels.Kinds;

public class RemoveRuleKind : IRuleKind
{
    public string Key => "remove";
    public string Title => "Remove";
    public string Summary => "Removes a part of the name";

    public IRuleOptions CreateOptions() => new RemoveRuleOptions();

    public IRuleEditorViewModel CreateEditor(IRuleOptions options)
        => new RemoveRuleEditorViewModel((RemoveRuleOptions)options);

    public string Describe(IRuleOptions options)
        => RemoveRuleDescription.Format((RemoveRuleOptions)options);
}

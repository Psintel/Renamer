using Renamer.App.Services.RuleDescriptions;
using Renamer.Domain.Rules;
using Renamer.Domain.Rules.InsertRule;

namespace Renamer.App.ViewModels.RuleViewModels.Kinds;

public class InsertRuleKind : IRuleKind
{
    public string Key => "insert";
    public string Title => "Insert";
    public string Summary => "Inserts a text into the name";

    public IRuleOptions CreateOptions() => new InsertRuleOptions();

    public IRuleEditorViewModel CreateEditor(IRuleOptions options)
        => new InsertRuleEditorViewModel((InsertRuleOptions)options);

    public string Describe(IRuleOptions options)
        => InsertRuleDescription.Format((InsertRuleOptions)options);
}

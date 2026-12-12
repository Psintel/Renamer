using Renamer.App.Services.RuleDescriptions;
using Renamer.Domain.Rules;
using Renamer.Domain.Rules.DateRule;

namespace Renamer.App.ViewModels.RuleViewModels.Kinds;

public class DateRuleKind : IRuleKind
{
    public string Key => "date";
    public string Title => "Date";
    public string Summary => "Finds and reformats a date in the name";

    public IRuleOptions CreateOptions() => new DateRuleOptions();

    public IRuleEditorViewModel CreateEditor(IRuleOptions options)
        => new DateRuleEditorViewModel((DateRuleOptions)options);

    public string Describe(IRuleOptions options)
        => DateRuleDescription.Format((DateRuleOptions)options);
}

using Renamer.Domain.Rules.CaseRule.Modes;

namespace Renamer.Domain.Rules.CaseRule;

public class CaseRuleOptions : IRuleOptions
{
    public string Key => "case";
    public string Title => "Case";

    public CaseMode Mode { get; set; } = CaseMode.TitleCase;

    public bool SkipExtension { get; set; }

    public IRenameRule CreateRule() => new CaseRule(this);

    public IRuleOptions Copy() => new CaseRuleOptions
    {
        Mode = Mode,
        SkipExtension = SkipExtension,
    };
}

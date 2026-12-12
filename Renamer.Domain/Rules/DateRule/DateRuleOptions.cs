using Renamer.Domain.Rules.DateRule.Modes;

namespace Renamer.Domain.Rules.DateRule;

public class DateRuleOptions : IRuleOptions
{
    public string Key => "date";
    public string Title => "Date";

    public string FindPattern { get; set; } = string.Empty;

    public string ReplacePattern { get; set; } = string.Empty;

    public DateOccurrence Occurrence { get; set; } = DateOccurrence.First;

    public bool WholeWord { get; set; }

    public bool SkipExtension { get; set; }

    public IRenameRule CreateRule() => new DateRule(this);

    public IRuleOptions Copy() => new DateRuleOptions
    {
        FindPattern = FindPattern,
        ReplacePattern = ReplacePattern,
        Occurrence = Occurrence,
        WholeWord = WholeWord,
        SkipExtension = SkipExtension,
    };
}

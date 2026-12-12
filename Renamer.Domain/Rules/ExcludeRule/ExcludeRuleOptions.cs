using Renamer.Domain.Rules.ExcludeRule.Modes;

namespace Renamer.Domain.Rules.ExcludeRule;

public class ExcludeRuleOptions : IRuleOptions
{
    public string Key => "exclude";
    public string Title => "Exclude";

    public string? Pattern { get; set; }

    public ExcludeOccurrence Occurrence { get; set; } = ExcludeOccurrence.All;

    public bool MatchCase { get; set; } = true;

    public bool WholeWord { get; set; }

    public bool SkipExtension { get; set; }

    public IRenameRule CreateRule() => new ExcludeRule(this);

    public IRuleOptions Copy() => new ExcludeRuleOptions
    {
        Pattern = Pattern,
        Occurrence = Occurrence,
        MatchCase = MatchCase,
        WholeWord = WholeWord,
        SkipExtension = SkipExtension,
    };
}

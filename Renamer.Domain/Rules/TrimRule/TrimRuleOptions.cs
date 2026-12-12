namespace Renamer.Domain.Rules.TrimRule;

public class TrimRuleOptions : IRuleOptions
{
    public string Key => "trim";
    public string Title => "Trim";

    public bool TrimSpaces { get; set; }
    public bool RemoveEmojis { get; set; }
    public bool ReplaceDiacritics { get; set; }
    public bool SkipExtension { get; set; }

    public IRenameRule CreateRule() => new TrimRule(this);

    public IRuleOptions Copy() => new TrimRuleOptions
    {
        TrimSpaces = TrimSpaces,
        RemoveEmojis = RemoveEmojis,
        ReplaceDiacritics = ReplaceDiacritics,
        SkipExtension = SkipExtension,
    };
}

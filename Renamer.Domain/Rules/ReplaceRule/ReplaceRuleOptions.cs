using Renamer.Domain.Rules.ReplaceRule.Modes;

namespace Renamer.Domain.Rules.ReplaceRule;

public class ReplaceRuleOptions : IRuleOptions
{
    public string Key => "replace";
    public string Title => "Replace";

    /// <summary>
    /// The text that is searched for in the name.
    /// </summary>
    public string? Find { get; set; }

    /// <summary>
    /// The text that takes its place. It can be empty: the found text is then removed.
    /// </summary>
    public string Replace { get; set; } = string.Empty;

    /// <summary>
    /// How many of the found texts are replaced: all of them, the first one or the last one.
    /// </summary>
    public ReplaceOccurrence Occurrence { get; set; } = ReplaceOccurrence.All;

    /// <summary>
    /// The case of the letters matters. The comparison is the same on every system.
    /// </summary>
    public bool MatchCase { get; set; } = true;

    /// <summary>
    /// Only the texts that are whole words are replaced: the letters and the digits around
    /// them are not a part of the word.
    /// </summary>
    public bool WholeWord { get; set; }

    /// <summary>
    /// The extension is not a part of the name: it is never searched in.
    /// </summary>
    public bool SkipExtension { get; set; }

    public IRenameRule CreateRule() => new ReplaceRule(this);

    public IRuleOptions Copy() => new ReplaceRuleOptions
    {
        Find = Find,
        Replace = Replace,
        Occurrence = Occurrence,
        MatchCase = MatchCase,
        WholeWord = WholeWord,
        SkipExtension = SkipExtension,
    };
}

using Renamer.Domain.Rules.InsertRule.Modes;

namespace Renamer.Domain.Rules.InsertRule;

public class InsertRuleOptions : IRuleOptions
{
    public string Key => "insert";
    public string Title => "Insert";

    /// <summary>
    /// Where the text goes: at a position, after a separator or before a separator.
    /// </summary>
    public InsertMode Mode { get; set; } = InsertMode.Position;

    /// <summary>
    /// The position is counted from the start of the name or from its end.
    /// </summary>
    public PositionDirection Direction { get; set; } = PositionDirection.FromStart;

    /// <summary>
    /// The position of the insertion, counted from the chosen edge of the name.
    /// The first position is the edge itself: from the start it is before the first
    /// character, from the end it is after the last character.
    /// </summary>
    public int? Position { get; set; }

    /// <summary>
    /// The text of the separator: the insertion goes right after it or right before it.
    /// It is a string, not a single character.
    /// </summary>
    public string? Separator { get; set; }

    /// <summary>
    /// The text that is inserted into the name. Ignored when the random text is on.
    /// </summary>
    public string Text { get; set; } = string.Empty;

    /// <summary>
    /// A random text is inserted instead of the plain text. The length and the
    /// characters of the random text are controlled by the options below.
    /// </summary>
    public bool UseRandomText { get; set; }

    /// <summary>
    /// The length of the random text.
    /// </summary>
    public int? RandomLength { get; set; } = 8;

    /// <summary>
    /// The letters a-z are a part of the pool of the random characters.
    /// </summary>
    public bool RandomLetters { get; set; } = true;

    /// <summary>
    /// The digits 0-9 are a part of the pool of the random characters.
    /// </summary>
    public bool RandomDigits { get; set; } = true;

    /// <summary>
    /// The characters that the user typed are a part of the pool of the random characters.
    /// </summary>
    public string? RandomCustom { get; set; }

    /// <summary>
    /// The extension is not a part of the name: the position and the separator are
    /// looked for in the name alone, and the text is inserted into the name.
    /// </summary>
    public bool SkipExtension { get; set; }

    public IRenameRule CreateRule() => new InsertRule(this);

    public IRuleOptions Copy() => new InsertRuleOptions
    {
        Mode = Mode,
        Direction = Direction,
        Position = Position,
        Separator = Separator,
        Text = Text,
        UseRandomText = UseRandomText,
        RandomLength = RandomLength,
        RandomLetters = RandomLetters,
        RandomDigits = RandomDigits,
        RandomCustom = RandomCustom,
        SkipExtension = SkipExtension,
    };
}

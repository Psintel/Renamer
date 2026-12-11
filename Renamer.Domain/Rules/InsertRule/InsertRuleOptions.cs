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
    /// The text that is inserted into the name.
    /// </summary>
    public string Text { get; set; } = string.Empty;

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
        SkipExtension = SkipExtension,
    };
}

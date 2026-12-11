using Renamer.Domain.Rules.RemoveRule.Modes;

namespace Renamer.Domain.Rules.RemoveRule;

public class RemoveRuleOptions : IRuleOptions
{
    public string Key => "remove";
    public string Title => "Remove";

    public RemoveModeFrom ModeFrom { get; set; }
    public int? Position { get; set; }
    public string? Separator { get; set; }

    public RemoveModeTo ModeTo { get; set; }
    public int? Count { get; set; }
    public string? SeparatorTo { get; set; }

    public bool SkipExtension { get; set; }
    public bool ReverseCounter { get; set; }
    public bool DontRemoveSeparators { get; set; }

    public IRenameRule CreateRule() => new RemoveRule(this);

    public IRuleOptions Copy() => new RemoveRuleOptions
    {
        ModeFrom = ModeFrom,
        Position = Position,
        Separator = Separator,
        ModeTo = ModeTo,
        Count = Count,
        SeparatorTo = SeparatorTo,
        SkipExtension = SkipExtension,
        ReverseCounter = ReverseCounter,
        DontRemoveSeparators = DontRemoveSeparators,
    };
}

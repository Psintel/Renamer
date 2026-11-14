using Renamer.Domain.Rules.RemoveRule.Modes;

namespace Renamer.Domain.Rules.RemoveRule;

public class RemoveRuleOptions : IRuleOptions
{
    public RemoveModeFrom ModeFrom { get; set; }
    public int? Position { get; set; }
    public string? Separator { get; set; }
    
    public RemoveModeTo ModeTo { get; set; }
    public int? Count { get; set; }
    public string? SeparatorTo { get; set; }
    public bool ToTheEnd { get; set; }

    public bool SkipExtension { get; set; }
    public bool ReverseCounter { get; set; }
    public bool DontRemoveSeparators { get; set; }
}
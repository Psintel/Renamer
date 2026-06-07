namespace Renamer.Domain.Rules.RemoveRule;

public class RemoveRuleOptions
{
    public RemoveMode Mode { get; set; } // Position or Separator
    public int? Position { get; set; }
    public string? Separator { get; set; }
    public int? Count { get; set; }

    public bool SkipExtension { get; set; }
    public bool ReverseCounter { get; set; }
    public bool DontRemoveSeparators { get; set; }
}
using Renamer.Domain.Models;
using Renamer.Domain.Rules.RemoveRule.Modes;

namespace Renamer.Domain.Rules.RemoveRule;

public class RemoveRule : RenameRuleBase
{
    private readonly RemoveRuleOptions _options;
    public override string Name { get; } = "Remove";

    public RemoveRule(RemoveRuleOptions options)
    {
        _options = options;
    }
    protected override RuleResult ApplyInternal(RenamingFile file)
    {
        var name = file.Name;

        (int start, int length)? range = CalculateRange(name, _options);

        if (range == null)
            return RuleResult.Failed(file, "Invalid range for Remove");

        var (start, length) = range.Value;
        
        var newName = name.Remove(start, length);
        return RuleResult.Success(new RenamingFile() {Name = newName, Path = file.Path});
    }
    private (int start, int length)? CalculateRange(string name, RemoveRuleOptions options)
    {
        var workingName = options.SkipExtension
            ? Path.GetFileNameWithoutExtension(name)
            : name;

        int start = CalculateStartIndex(workingName, options);
        if (start < 0) return null;

        int end = CalculateEndIndex(workingName, options, start);
        if (end < start) return null;

        return (start, end - start);
    }
    private int CalculateStartIndex(string name, RemoveRuleOptions options)
    {
        return options.ModeFrom switch
        {
            RemoveModeFrom.Position => options.Position ?? 0,
            RemoveModeFrom.Separator => GetStartSeparatorIndex(name, options),
            _ => 0
        };
    }

    private int CalculateEndIndex(string name, RemoveRuleOptions options, int start)
    {
        return options.ModeTo switch
        {
            RemoveModeTo.Count => start + (options.Count ?? 0),
            RemoveModeTo.Separator => GetEndSeparatorIndex(name, options),
            RemoveModeTo.ToTheEnd => name.Length,
            _ => 0
        };
    }

    private int GetStartSeparatorIndex(string name, RemoveRuleOptions options)
    {
        int index = FindSeparatorIndex(name, options.Separator, options.ReverseCounter);
        
        if (options.DontRemoveSeparators)
        {
            index += 1;
        }
        
        return index;
    }
    private int GetEndSeparatorIndex(string name, RemoveRuleOptions options)
    {
        int index = FindSeparatorIndex(name, options.SeparatorTo!, options.ReverseCounter);

        if (options.DontRemoveSeparators)
        {
            index -= 1;
        }

        if (index < 0) return -1; 
        
        return index + options.SeparatorTo!.Length; 
    }
    private int FindSeparatorIndex(string name, string separator, bool reverse)
    {
        if (string.IsNullOrEmpty(separator))
            return -1;

        if (!reverse)
            return name.IndexOf(separator);

        return name.LastIndexOf(separator);
    }
}
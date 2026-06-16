using Renamer.Domain.Enums;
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

        var rangeResult = CalculateRange(name, _options);

        if (!rangeResult.IsSuccess)
        {
            return RuleResult.Failed(file, new RuleError(
                Name, 
                rangeResult.ErrorCode.Value, 
                $"{Name} failed due to invalid range configuration"));
        }
        
        var newName = name.Remove(rangeResult.Start, rangeResult.Length);
        return RuleResult.Success(new RenamingFile(newName, file.Path));
    }
    private RangeResult CalculateRange(string name, RemoveRuleOptions options)
    {
        var workingName = options.SkipExtension
            ? Path.GetFileNameWithoutExtension(name)
            : name;

        int start = CalculateStartIndex(workingName, options);
        
        if (start < 0)
        {
            return RangeResult.Failure(RuleErrorCode.InvalidSeparator);
        }

        int end = CalculateEndIndex(workingName, options, start);
        if (end < 0)
        {
            return  RangeResult.Failure(RuleErrorCode.InvalidSeparator);
        }
        else if (end < start)
        {
            return RangeResult.Failure(RuleErrorCode.InvalidRange);
        }

        return RangeResult.Success(start, end - start);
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
    private class RangeResult
    {
        public int Start { get; }
        public int Length { get; }
        public RuleErrorCode? ErrorCode { get; }

        public bool IsSuccess => ErrorCode is null;

        private RangeResult(int start, int length)
        {
            Start = start;
            Length = length;
        }

        private RangeResult(RuleErrorCode errorCode)
        {
            ErrorCode = errorCode;
        }

        public static RangeResult Success(int start, int length)
            => new(start, length);

        public static RangeResult Failure(RuleErrorCode errorCode)
            => new(errorCode);
    }
}
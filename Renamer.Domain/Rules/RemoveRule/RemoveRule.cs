using Renamer.Domain.Enums;
using Renamer.Domain.Models;
using Renamer.Domain.Rules.RemoveRule.Modes;

namespace Renamer.Domain.Rules.RemoveRule;

public class RemoveRule : RenameRuleBase
{
    private readonly RemoveRuleOptions _options;
    public override string Name => _options.Title;

    public RemoveRule(RemoveRuleOptions options)
    {
        _options = options;
    }
    protected override RuleResult ApplyInternal(RenamingFile file)
    {
        var validationError = ValidateOptions();

        if (validationError is not null)
        {
            return RuleResult.Failed(file, Name, validationError);
        }
        
        var range = CalculateRange(file.Name);

        if (range.Status == RangeStatus.Skipped)
            return RuleResult.Skipped(file, Name);

        if (range.Status == RangeStatus.Failed)
            return RuleResult.Failed(file, Name, range.RuleError!);

        if (range.Start is null || range.Length is null)
            return RuleResult.Failed(
                file,
                Name,
                new RuleError(RuleErrorCode.InvalidRange, "Computed range is missing start or length"));

        var newName = file.Name.Remove(range.Start.Value, range.Length.Value);

        if (string.IsNullOrEmpty(newName))
        {
            return RuleResult.Failed(
                file,
                Name,
                new RuleError(
                    RuleErrorCode.EmptyResult,
                    "Removing the range would leave an empty name"));
        }

        return RuleResult.Success(file.WithName(newName), Name);
    }
    private RangeResult CalculateRange(string name)
    {
        var workingName = GetWorkingName(name);
        
        var start = CalculateStartIndex(workingName);

        if (start is null)
        {
            return RangeResult.Skipped(new RuleError(RuleErrorCode.Skipped, "Skipped"));
        }

        if (start < 0 || start > workingName.Length)
        {
            return RangeResult.Failure(
                new RuleError(
                    RuleErrorCode.InvalidRange,
                    "Start index is outside the file name"));
        }

        var end = CalculateEndIndex(workingName, start.Value);

        if (end is null)
        {
            return RangeResult.Skipped(new RuleError(RuleErrorCode.Skipped, "Skipped"));
        }

        if (end < start || end > workingName.Length)
        {
            return RangeResult.Failure(
                new RuleError(
                    RuleErrorCode.InvalidRange,
                    "End index is outside the valid range"));
        }

        return RangeResult.Success(
            start.Value,
            end.Value - start.Value);
    }
    private int? CalculateStartIndex(string name)
    {
        return _options.ModeFrom switch
        {
            RemoveModeFrom.Position => _options.Position ?? 0,
            RemoveModeFrom.Separator => GetStartSeparatorIndex(name),
            _ => throw new ArgumentOutOfRangeException()
        };
    }
    private int? CalculateEndIndex(string name, int? start)
    {
        return _options.ModeTo switch
        {
            RemoveModeTo.Count =>
                (start ?? 0) + (_options.Count ?? 0),

            RemoveModeTo.Separator =>
                GetEndSeparatorIndex(name, start ?? 0),

            RemoveModeTo.ToTheEnd =>
                name.Length,

            _ => throw new ArgumentOutOfRangeException()
        };
    }
    private int? GetEndSeparatorIndex(string name, int start)
    {
        var separator = _options.SeparatorTo!;

        var index = FindSeparatorIndex(name, separator);

        if (index is null)
        {
            return null;
        }

        if (index == start)
        {
            index = FindNextSeparatorIndex(name, separator, start);

            if (index is null)
            {
                return null;
            }
        }

        return _options.DontRemoveSeparators ? index : index + separator.Length;
    }
    
    private int? FindNextSeparatorIndex(
        string name,
        string separator,
        int currentIndex)
    {
        int index;

        if (_options.ReverseCounter)
        {
            var searchFrom = currentIndex - 1;

            if (searchFrom < 0)
                return null;

            index = name.LastIndexOf(
                separator,
                searchFrom,
                StringComparison.Ordinal);
        }
        else
        {
            var searchFrom = currentIndex + separator.Length;

            if (searchFrom >= name.Length)
                return null;

            index = name.IndexOf(
                separator,
                searchFrom,
                StringComparison.Ordinal);
        }

        return index >= 0 ? index : null;
    }

    private int? GetStartSeparatorIndex(string name)
    {
        var separator = _options.Separator!;

        var index = FindSeparatorIndex(name, separator);

        if (index is null)
        {
            return null;
        }
        
        return _options.DontRemoveSeparators ? index + separator.Length : index;
    }
    private int? FindSeparatorIndex(string name, string separator)
    {
        var index = _options.ReverseCounter
            ? name.LastIndexOf(separator, StringComparison.Ordinal)
            : name.IndexOf(separator, StringComparison.Ordinal);

        return index >= 0 ? index : null;
    }

    private RuleError? ValidateOptions()
    {
        if (_options.ModeFrom == RemoveModeFrom.Position &&
            (_options.Position is null || _options.Position is < 0))
        {
            return new RuleError(
                RuleErrorCode.InvalidRange,
                "Position cannot be negative");
        }

        if (_options.ModeFrom == RemoveModeFrom.Separator &&
            string.IsNullOrEmpty(_options.Separator))
        {
            return new RuleError(
                RuleErrorCode.InvalidSeparator,
                "Start separator cannot be empty");
        }

        if (_options.ModeTo == RemoveModeTo.Count && (_options.Count is < 0 || _options.Count is null))
        {
            return new RuleError(
                RuleErrorCode.InvalidRange,
                "Count cannot be negative");
        }

        if (_options.ModeTo == RemoveModeTo.Separator &&
            string.IsNullOrEmpty(_options.SeparatorTo))
        {
            return new RuleError(
                RuleErrorCode.InvalidSeparator,
                "End separator cannot be empty");
        }

        return null;
    }

    private string GetWorkingName(string name)
    {
        return _options.SkipExtension ? Path.GetFileNameWithoutExtension(name) : name;
    }
    private enum RangeStatus
    {
        Success,
        Skipped,
        Failed
    }
    private class RangeResult
    {
        public RangeStatus Status { get; set; }
        public int? Start { get; }
        public int? Length { get; }
        public RuleError? RuleError { get; }

        private RangeResult(RangeStatus status, int? start, int? length)
        {
            Status = status;
            Start = start;
            Length = length;
        }

        private RangeResult(RangeStatus status, RuleError ruleError)
        {
            Status = status;
            RuleError = ruleError;
        }

        public static RangeResult Success(int? start, int? length)
            => new(RangeStatus.Success, start, length);

        public static RangeResult Skipped(RuleError ruleError)
            => new(RangeStatus.Skipped, ruleError);
        public static RangeResult Failure(RuleError ruleError)
            => new(RangeStatus.Failed, ruleError);
    }
}
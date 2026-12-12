using System;
using System.IO;
using System.Text;
using Renamer.Domain.Enums;
using Renamer.Domain.Models;
using Renamer.Domain.Rules.ExcludeRule.Modes;

namespace Renamer.Domain.Rules.ExcludeRule;

public class ExcludeRule : RenameRuleBase
{
    private readonly ExcludeRuleOptions _options;

    public override string Name => _options.Title;

    public ExcludeRule(ExcludeRuleOptions options)
    {
        _options = options;
    }

    protected override RuleResult ApplyInternal(RenamingFile file)
    {
        if (string.IsNullOrEmpty(_options.Pattern))
        {
            return RuleResult.Failed(
                file,
                Name,
                new RuleError(
                    RuleErrorCode.InvalidSearch,
                    "The pattern to exclude cannot be empty"));
        }

        var workingName = GetWorkingName(file.Name);

        var extension = file.Name[workingName.Length..];

        var newWorkingName = ExcludePattern(workingName);

        if (newWorkingName is null)
        {
            return RuleResult.Skipped(file, Name);
        }

        var newName = newWorkingName + extension;

        if (string.IsNullOrEmpty(newName))
        {
            return RuleResult.Failed(
                file,
                Name,
                new RuleError(
                    RuleErrorCode.EmptyResult,
                    "Excluding the pattern would leave an empty name"));
        }

        return RuleResult.Success(file.WithName(newName), Name);
    }

    private string? ExcludePattern(string name)
    {
        var comparison = _options.MatchCase
            ? StringComparison.Ordinal
            : StringComparison.OrdinalIgnoreCase;

        var pattern = _options.Pattern!;

        switch (_options.Occurrence)
        {
            case ExcludeOccurrence.First:
            {
                var index = FindIndex(name, pattern, 0, comparison);

                return index < 0 ? null : name.Remove(index, pattern.Length);
            }

            case ExcludeOccurrence.Last:
            {
                var index = FindLastIndex(name, pattern, comparison);

                return index < 0 ? null : name.Remove(index, pattern.Length);
            }

            default:
            {
                var result = new StringBuilder();
                var position = 0;
                var found = false;

                while (position <= name.Length - pattern.Length)
                {
                    var index = FindIndex(name, pattern, position, comparison);

                    if (index < 0)
                        break;

                    found = true;

                    result.Append(name, position, index - position);

                    position = index + pattern.Length;
                }

                if (!found)
                    return null;

                result.Append(name, position, name.Length - position);

                return result.ToString();
            }
        }
    }

    private int FindIndex(
        string name,
        string pattern,
        int startIndex,
        StringComparison comparison)
    {
        var position = startIndex;

        while (position <= name.Length - pattern.Length)
        {
            var index = name.IndexOf(pattern, position, comparison);

            if (index < 0)
                return -1;

            if (IsWholeWord(name, index, pattern.Length))
                return index;

            position = index + 1;
        }

        return -1;
    }

    private int FindLastIndex(
        string name,
        string pattern,
        StringComparison comparison)
    {
        var result = -1;

        var position = 0;

        while (position <= name.Length - pattern.Length)
        {
            var index = FindIndex(name, pattern, position, comparison);

            if (index < 0)
                break;

            result = index;

            position = index + 1;
        }

        return result;
    }

    private bool IsWholeWord(string name, int index, int length)
    {
        if (!_options.WholeWord)
            return true;

        if (index > 0 && IsWordCharacter(name[index - 1]))
            return false;

        var end = index + length;

        if (end < name.Length && IsWordCharacter(name[end]))
            return false;

        return true;
    }

    private static bool IsWordCharacter(char character)
        => char.IsLetterOrDigit(character) || character == '_';

    private string GetWorkingName(string name)
    {
        return _options.SkipExtension ? Path.GetFileNameWithoutExtension(name) : name;
    }
}

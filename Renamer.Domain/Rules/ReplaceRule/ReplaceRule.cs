using System;
using System.IO;
using System.Text;
using Renamer.Domain.Enums;
using Renamer.Domain.Models;
using Renamer.Domain.Rules.ReplaceRule.Modes;

namespace Renamer.Domain.Rules.ReplaceRule;

public class ReplaceRule : RenameRuleBase
{
    private readonly ReplaceRuleOptions _options;

    public override string Name => _options.Title;

    public ReplaceRule(ReplaceRuleOptions options)
    {
        _options = options;
    }

    protected override RuleResult ApplyInternal(RenamingFile file)
    {
        if (string.IsNullOrEmpty(_options.Find))
        {
            return RuleResult.Failed(
                file,
                Name,
                new RuleError(
                    RuleErrorCode.InvalidSearch,
                    "The text to search for cannot be empty"));
        }

        var workingName = GetWorkingName(file.Name);

        var extension = file.Name[workingName.Length..];

        var newWorkingName = ApplyReplacement(workingName);

        if (newWorkingName is null)
        {
            // The text is not in the name: the name stays the same.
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
                    "The replacement would leave an empty name"));
        }

        return RuleResult.Success(file.WithName(newName), Name);
    }

    /// <summary>
    /// Replaces the found texts in the name. It returns null when nothing is found.
    /// </summary>
    private string? ApplyReplacement(string name)
    {
        var comparison = _options.MatchCase
            ? StringComparison.Ordinal
            : StringComparison.OrdinalIgnoreCase;

        var find = _options.Find!;

        switch (_options.Occurrence)
        {
            case ReplaceOccurrence.First:
            {
                var index = FindIndex(name, find, 0, comparison);

                return index < 0 ? null : ReplaceAt(name, index, find.Length);
            }

            case ReplaceOccurrence.Last:
            {
                var index = FindLastIndex(name, find, comparison);

                return index < 0 ? null : ReplaceAt(name, index, find.Length);
            }

            default:
            {
                var result = new StringBuilder();

                var position = 0;
                var found = false;

                while (position <= name.Length - find.Length)
                {
                    var index = FindIndex(name, find, position, comparison);

                    if (index < 0)
                        break;

                    found = true;

                    result.Append(name, position, index - position);
                    result.Append(_options.Replace);

                    position = index + find.Length;
                }

                if (!found)
                    return null;

                result.Append(name, position, name.Length - position);

                return result.ToString();
            }
        }
    }

    private string ReplaceAt(string name, int index, int length)
    {
        return name[..index]
            + _options.Replace
            + name[(index + length)..];
    }

    /// <summary>
    /// The index of the first text that is found from the given place. The texts that
    /// are not whole words are skipped when the rule looks for the whole words only.
    /// </summary>
    private int FindIndex(
        string name,
        string find,
        int startIndex,
        StringComparison comparison)
    {
        var position = startIndex;

        while (position <= name.Length - find.Length)
        {
            var index = name.IndexOf(find, position, comparison);

            if (index < 0)
                return -1;

            if (IsWholeWord(name, index, find.Length))
                return index;

            position = index + 1;
        }

        return -1;
    }

    /// <summary>
    /// The index of the last text that is found.
    /// </summary>
    private int FindLastIndex(
        string name,
        string find,
        StringComparison comparison)
    {
        var result = -1;

        var position = 0;

        while (position <= name.Length - find.Length)
        {
            var index = name.IndexOf(find, position, comparison);

            if (index < 0)
                break;

            if (IsWholeWord(name, index, find.Length))
                result = index;

            position = index + 1;
        }

        return result;
    }

    /// <summary>
    /// The text is a whole word when the letters and the digits around it are not a
    /// part of the word.
    /// </summary>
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

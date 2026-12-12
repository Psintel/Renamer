using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Renamer.Domain.Enums;
using Renamer.Domain.Models;
using Renamer.Domain.Rules.DateRule.Modes;

namespace Renamer.Domain.Rules.DateRule;

public class DateRule : RenameRuleBase
{
    private readonly DateRuleOptions _options;

    private static readonly (string Token, string Group, string Pattern)[] Tokens =
    [
        ("YYYY", "year", @"\d{4}"),
        ("MI", "minute", @"\d{2}"),
        ("SS", "second", @"\d{2}"),
        ("YY", "year", @"\d{2}"),
        ("MM", "month", @"\d{2}"),
        ("DD", "day", @"\d{2}"),
        ("HH", "hour", @"\d{2}"),
    ];

    public override string Name => _options.Title;

    public DateRule(DateRuleOptions options)
    {
        _options = options;
    }

    protected override RuleResult ApplyInternal(RenamingFile file)
    {
        if (string.IsNullOrEmpty(_options.FindPattern))
        {
            return RuleResult.Failed(
                file,
                Name,
                new RuleError(
                    RuleErrorCode.InvalidSearch,
                    "The find pattern cannot be empty"));
        }

        var (regex, dotNetFormat) = BuildRegexAndFormat(_options.FindPattern);

        if (regex is null)
        {
            return RuleResult.Failed(
                file,
                Name,
                new RuleError(
                    RuleErrorCode.InvalidSearch,
                    "The find pattern must contain at least YYYY, MM and DD"));
        }

        var (stem, extension) = SplitName(file.Name);
        var target = _options.SkipExtension ? stem : file.Name;

        var newName = ReplaceDates(target, regex, dotNetFormat);

        if (newName is null)
            return RuleResult.Skipped(file, Name);

        var result = _options.SkipExtension ? newName + extension : newName;

        if (string.IsNullOrEmpty(result))
        {
            return RuleResult.Failed(
                file,
                Name,
                new RuleError(
                    RuleErrorCode.EmptyResult,
                    "The date replacement would leave an empty name"));
        }

        return RuleResult.Success(file.WithName(result), Name);
    }

    private string? ReplaceDates(string value, Regex regex, string dotNetFormat)
    {
        var matches = regex.Matches(value);

        if (matches.Count == 0)
            return null;

        var selected = _options.Occurrence switch
        {
            DateOccurrence.First => new[] { matches[0] },
            DateOccurrence.Last => new[] { matches[^1] },
            _ => matches.Cast<Match>().ToArray(),
        };

        var builder = new StringBuilder(value);
        var offset = 0;
        var replaced = false;

        foreach (var match in selected.OrderBy(m => m.Index))
        {
            if (_options.WholeWord && !IsWholeWord(value, match.Index, match.Length))
                continue;

            if (!DateTime.TryParseExact(
                match.Value,
                dotNetFormat,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var date))
            {
                continue;
            }

            var replacement = FormatDate(date, _options.ReplacePattern);

            builder.Remove(match.Index + offset, match.Length);
            builder.Insert(match.Index + offset, replacement);

            offset += replacement.Length - match.Length;
            replaced = true;
        }

        return replaced ? builder.ToString() : null;
    }

    private static bool IsWholeWord(string name, int index, int length)
    {
        if (index > 0 && IsWordCharacter(name[index - 1]))
            return false;

        var end = index + length;

        if (end < name.Length && IsWordCharacter(name[end]))
            return false;

        return true;
    }

    private static bool IsWordCharacter(char c)
        => char.IsLetterOrDigit(c) || c == '_';

    private static string FormatDate(DateTime date, string pattern)
    {
        var builder = new StringBuilder(pattern.Length);
        var i = 0;

        while (i < pattern.Length)
        {
            var matched = false;

            foreach (var (token, _, _) in Tokens)
            {
                if (i + token.Length <= pattern.Length &&
                    pattern.Substring(i, token.Length) == token)
                {
                    builder.Append(FormatToken(date, token));
                    i += token.Length;
                    matched = true;
                    break;
                }
            }

            if (!matched)
            {
                builder.Append(pattern[i]);
                i++;
            }
        }

        return builder.ToString();
    }

    private static string FormatToken(DateTime date, string token)
        => token switch
        {
            "YYYY" => date.ToString("yyyy", CultureInfo.InvariantCulture),
            "YY" => date.ToString("yy", CultureInfo.InvariantCulture),
            "MM" => date.ToString("MM", CultureInfo.InvariantCulture),
            "DD" => date.ToString("dd", CultureInfo.InvariantCulture),
            "HH" => date.ToString("HH", CultureInfo.InvariantCulture),
            "MI" => date.ToString("mm", CultureInfo.InvariantCulture),
            "SS" => date.ToString("ss", CultureInfo.InvariantCulture),
            _ => token,
        };

    private static (Regex? Regex, string DotNetFormat) BuildRegexAndFormat(string pattern)
    {
        var regexBuilder = new StringBuilder();
        var formatBuilder = new StringBuilder();
        var usedGroups = new HashSet<string>();
        var hasYear = false;
        var hasMonth = false;
        var hasDay = false;
        var i = 0;

        while (i < pattern.Length)
        {
            var matched = false;

            foreach (var (token, group, regex) in Tokens)
            {
                if (i + token.Length <= pattern.Length &&
                    pattern.Substring(i, token.Length) == token)
                {
                    if (usedGroups.Add(group))
                        regexBuilder.Append($"(?<{group}>{regex})");
                    else
                        regexBuilder.Append($"(?:{regex})");

                    formatBuilder.Append(token switch
                    {
                        "YYYY" => "yyyy",
                        "YY" => "yy",
                        "MM" => "MM",
                        "DD" => "dd",
                        "HH" => "HH",
                        "MI" => "mm",
                        "SS" => "ss",
                        _ => token,
                    });

                    if (group == "year") hasYear = true;
                    if (group == "month") hasMonth = true;
                    if (group == "day") hasDay = true;

                    i += token.Length;
                    matched = true;
                    break;
                }
            }

            if (!matched)
            {
                regexBuilder.Append(Regex.Escape(pattern[i].ToString()));
                formatBuilder.Append(pattern[i]);
                i++;
            }
        }

        if (!hasYear || !hasMonth || !hasDay)
            return (null, string.Empty);

        return (new Regex(regexBuilder.ToString(), RegexOptions.Compiled), formatBuilder.ToString());
    }

    private static (string Stem, string Extension) SplitName(string name)
    {
        var extension = Path.GetExtension(name);
        var stem = extension.Length == 0 ? name : name[..^extension.Length];
        return (stem, extension);
    }
}

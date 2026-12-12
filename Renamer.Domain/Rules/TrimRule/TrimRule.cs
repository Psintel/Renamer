using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using Renamer.Domain.Enums;
using Renamer.Domain.Models;

namespace Renamer.Domain.Rules.TrimRule;

public class TrimRule : RenameRuleBase
{
    private readonly TrimRuleOptions _options;

    private static readonly Regex EmojiPattern = new(
        "[" +
        char.ConvertFromUtf32(0x1F300) + "-" + char.ConvertFromUtf32(0x1F9FF) +
        char.ConvertFromUtf32(0x1FA00) + "-" + char.ConvertFromUtf32(0x1FAFF) +
        char.ConvertFromUtf32(0x2600) + "-" + char.ConvertFromUtf32(0x27BF) +
        char.ConvertFromUtf32(0x2300) + "-" + char.ConvertFromUtf32(0x23FF) +
        char.ConvertFromUtf32(0x2B50) + "-" + char.ConvertFromUtf32(0x2BFF) +
        char.ConvertFromUtf32(0xFE0F) +
        char.ConvertFromUtf32(0x200D) +
        char.ConvertFromUtf32(0x20E3) +
        "]",
        RegexOptions.Compiled);

    private static readonly Regex MultiSpace = new(@"\s+", RegexOptions.Compiled);

    public override string Name => _options.Title;

    public TrimRule(TrimRuleOptions options)
    {
        _options = options;
    }

    protected override RuleResult ApplyInternal(RenamingFile file)
    {
        var (stem, extension) = SplitName(file.Name);

        var result = _options.SkipExtension ? stem : file.Name;

        if (_options.RemoveEmojis)
            result = RemoveEmojis(result);

        if (_options.ReplaceDiacritics)
            result = RemoveDiacritics(result);

        if (_options.TrimSpaces)
            result = CollapseWhitespace(result);

        var newName = _options.SkipExtension ? result + extension : result;

        if (string.IsNullOrEmpty(newName))
        {
            return RuleResult.Failed(
                file,
                Name,
                new RuleError(
                    RuleErrorCode.EmptyResult,
                    "The cleanup would leave an empty name"));
        }

        return RuleResult.Success(file.WithName(newName), Name);
    }

    private static string RemoveEmojis(string value)
        => EmojiPattern.Replace(value, string.Empty);

    private static string RemoveDiacritics(string value)
    {
        var normalized = value.Normalize(NormalizationForm.FormD);
        var builder = new StringBuilder(normalized.Length);

        foreach (var c in normalized)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                builder.Append(c);
        }

        return builder.ToString();
    }

    private static string CollapseWhitespace(string value)
        => MultiSpace.Replace(value.Trim(), " ");

    private static (string Stem, string Extension) SplitName(string name)
    {
        var extension = Path.GetExtension(name);
        var stem = extension.Length == 0 ? name : name[..^extension.Length];
        return (stem, extension);
    }
}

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
    {
        var builder = new StringBuilder(value.Length);
        var i = 0;

        while (i < value.Length)
        {
            var code = char.ConvertToUtf32(value, i);
            var charLength = char.IsSurrogatePair(value, i) ? 2 : 1;

            if (!IsEmoji(code))
                builder.Append(value, i, charLength);

            i += charLength;
        }

        return builder.ToString();
    }

    private static bool IsEmoji(int code)
        => code is >= 0x1F300 and <= 0x1F9FF
            or >= 0x1FA00 and <= 0x1FAFF
            or >= 0x2600 and <= 0x27BF
            or >= 0x2300 and <= 0x23FF
            or >= 0x2B50 and <= 0x2BFF
            or code == 0xFE0F
            or code == 0x200D
            or code == 0x20E3;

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

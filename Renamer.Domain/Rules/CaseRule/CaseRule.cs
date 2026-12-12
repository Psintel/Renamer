using System.IO;
using System.Text;
using Renamer.Domain.Enums;
using Renamer.Domain.Models;
using Renamer.Domain.Rules.CaseRule.Modes;

namespace Renamer.Domain.Rules.CaseRule;

public class CaseRule : RenameRuleBase
{
    private readonly CaseRuleOptions _options;

    public override string Name => _options.Title;

    public CaseRule(CaseRuleOptions options)
    {
        _options = options;
    }

    protected override RuleResult ApplyInternal(RenamingFile file)
    {
        var name = file.Name;

        if (string.IsNullOrEmpty(name))
        {
            return RuleResult.Failed(
                file,
                Name,
                new RuleError(
                    RuleErrorCode.EmptyResult,
                    "The name is empty"));
        }

        var (stem, extension) = SplitName(name);

        var newName = _options.Mode switch
        {
            CaseMode.ExtensionUpper => stem + extension.ToUpperInvariant(),
            CaseMode.ExtensionLower => stem + extension.ToLowerInvariant(),
            _ => ApplyNameCase(_options.Mode, _options.SkipExtension ? stem : name)
                + (_options.SkipExtension ? extension : string.Empty)
        };

        if (string.IsNullOrEmpty(newName))
        {
            return RuleResult.Failed(
                file,
                Name,
                new RuleError(
                    RuleErrorCode.EmptyResult,
                    "The change of the case would leave an empty name"));
        }

        return RuleResult.Success(file.WithName(newName), Name);
    }

    private static string ApplyNameCase(CaseMode mode, string value)
        => mode switch
        {
            CaseMode.TitleCase => ApplyTitleCase(value),
            CaseMode.LowerCase => value.ToLowerInvariant(),
            CaseMode.UpperCase => value.ToUpperInvariant(),
            CaseMode.InvertCase => InvertCase(value),
            CaseMode.FirstCapital => ApplyFirstCapital(value),
            _ => throw new ArgumentOutOfRangeException(nameof(mode))
        };

    private static string ApplyTitleCase(string value)
    {
        var builder = new StringBuilder(value.Length);
        var newWord = true;

        foreach (var character in value)
        {
            if (char.IsLetterOrDigit(character))
            {
                builder.Append(newWord ? char.ToUpperInvariant(character) : character);
                newWord = false;
            }
            else
            {
                builder.Append(character);
                newWord = true;
            }
        }

        return builder.ToString();
    }

    private static string ApplyFirstCapital(string value)
    {
        if (value.Length == 0)
            return value;

        return char.ToUpperInvariant(value[0]) + value[1..];
    }

    private static string InvertCase(string value)
    {
        var builder = new StringBuilder(value.Length);

        foreach (var character in value)
        {
            if (char.IsLower(character))
                builder.Append(char.ToUpperInvariant(character));
            else if (char.IsUpper(character))
                builder.Append(char.ToLowerInvariant(character));
            else
                builder.Append(character);
        }

        return builder.ToString();
    }

    private static (string Stem, string Extension) SplitName(string name)
    {
        var extension = Path.GetExtension(name);
        var stem = extension.Length == 0 ? name : name[..^extension.Length];
        return (stem, extension);
    }
}

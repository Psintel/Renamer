using System;
using System.IO;
using System.Text;
using Renamer.Domain.Enums;
using Renamer.Domain.Models;
using Renamer.Domain.Rules.InsertRule.Modes;

namespace Renamer.Domain.Rules.InsertRule;

public class InsertRule : RenameRuleBase
{
    private readonly InsertRuleOptions _options;

    public override string Name => _options.Title;

    public InsertRule(InsertRuleOptions options)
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

        var text = GetText();

        if (string.IsNullOrEmpty(text))
        {
            return RuleResult.Skipped(file, Name);
        }

        var workingName = GetWorkingName(file.Name);

        var extension = file.Name[workingName.Length..];

        var index = CalculateIndex(workingName);

        if (index is null)
        {
            return RuleResult.Skipped(file, Name);
        }

        if (index < 0 || index > workingName.Length)
        {
            return RuleResult.Failed(
                file,
                Name,
                new RuleError(
                    RuleErrorCode.InvalidRange,
                    "The position is outside the file name"));
        }

        var newName = workingName.Insert(index.Value, text) + extension;

        if (string.IsNullOrEmpty(newName))
        {
            return RuleResult.Failed(
                file,
                Name,
                new RuleError(
                    RuleErrorCode.EmptyResult,
                    "The insertion would leave an empty name"));
        }

        return RuleResult.Success(file.WithName(newName), Name);
    }

    private string GetText()
    {
        if (!_options.UseRandomText)
            return _options.Text;

        return GenerateRandomText();
    }

    private string GenerateRandomText()
    {
        var pool = BuildCharacterPool();

        if (pool.Length == 0)
            return string.Empty;

        var length = _options.RandomLength ?? 0;

        if (length <= 0)
            return string.Empty;

        var builder = new StringBuilder(length);

        for (var i = 0; i < length; i++)
            builder.Append(pool[Random.Shared.Next(pool.Length)]);

        return builder.ToString();
    }

    private string BuildCharacterPool()
    {
        var builder = new StringBuilder();

        if (_options.RandomLetters)
            builder.Append("abcdefghijklmnopqrstuvwxyz");

        if (_options.RandomDigits)
            builder.Append("0123456789");

        if (!string.IsNullOrEmpty(_options.RandomCustom))
            builder.Append(_options.RandomCustom);

        return builder.ToString();
    }

    private int? CalculateIndex(string name)
    {
        switch (_options.Mode)
        {
            case InsertMode.Position:
                return CalculatePositionIndex(name);

            case InsertMode.After:
            {
                var index = FindSeparatorIndex(name);

                return index is null ? null : index.Value + _options.Separator!.Length;
            }

            case InsertMode.Before:
                return FindSeparatorIndex(name);

            default:
                throw new ArgumentOutOfRangeException();
        }
    }

    private int CalculatePositionIndex(string name)
    {
        var position = _options.Position!.Value;

        return _options.Direction == PositionDirection.FromEnd
            ? name.Length - position + 1
            : position - 1;
    }

    private int? FindSeparatorIndex(string name)
    {
        var separator = _options.Separator!;

        var index = name.IndexOf(separator, StringComparison.Ordinal);

        return index >= 0 ? index : null;
    }

    private string GetWorkingName(string name)
    {
        return _options.SkipExtension ? Path.GetFileNameWithoutExtension(name) : name;
    }

    private RuleError? ValidateOptions()
    {
        if (_options.Mode == InsertMode.Position &&
            (_options.Position is null || _options.Position < 1))
        {
            return new RuleError(
                RuleErrorCode.InvalidRange,
                "Position cannot be negative");
        }

        if (_options.Mode != InsertMode.Position &&
            string.IsNullOrEmpty(_options.Separator))
        {
            return new RuleError(
                RuleErrorCode.InvalidSeparator,
                "Separator cannot be empty");
        }

        if (_options.UseRandomText)
        {
            if (_options.RandomLength is null || _options.RandomLength < 1)
            {
                return new RuleError(
                    RuleErrorCode.InvalidRange,
                    "The length of the random text must be at least 1");
            }

            if (BuildCharacterPool().Length == 0)
            {
                return new RuleError(
                    RuleErrorCode.InvalidSearch,
                    "At least one character source must be selected");
            }
        }

        return null;
    }
}

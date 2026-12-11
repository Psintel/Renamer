using System;
using System.IO;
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

        if (string.IsNullOrEmpty(_options.Text))
        {
            return RuleResult.Skipped(file, Name);
        }

        var workingName = GetWorkingName(file.Name);

        var extension = file.Name[workingName.Length..];

        var index = CalculateIndex(workingName);

        if (index is null)
        {
            // The separator is not in the name: there is nothing to do with this file.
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

        var newName = workingName.Insert(index.Value, _options.Text) + extension;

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

    /// <summary>
    /// The place of the insertion in the name. It is null when the separator of the rule
    /// is not in the name.
    /// </summary>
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

    /// <summary>
    /// The position is counted from the chosen edge of the name: the first position is
    /// the edge itself.
    /// </summary>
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

        return null;
    }
}

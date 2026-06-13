using Renamer.Application.DTOs;
using Renamer.Domain.Rules;
using Renamer.Domain.Rules.RemoveRule;
using Renamer.Domain.Rules.RemoveRule.Modes;

namespace Renamer.Application.Services;

public static class RuleFactory
{
    public static IRenameRule Create(RuleDto dto)
    {
        return dto.Type switch
        {
            "Remove" => new RemoveRule(new RemoveRuleOptions
            {
                ModeFrom = Enum.Parse<RemoveModeFrom>(dto.Parameters["ModeFrom"]),
                Position = Int32.Parse(dto.Parameters["Position"]),
                Separator = dto.Parameters["Separator"],
                ModeTo = Enum.Parse<RemoveModeTo>(dto.Parameters["ModeTo"]),
                Count = Int32.Parse(dto.Parameters["Count"]),
                SeparatorTo = dto.Parameters["SeparatorTo"],
                ToTheEnd = bool.Parse(dto.Parameters["ToTheEnd"]),
                SkipExtension = bool.Parse(dto.Parameters["SkipExtension"]),
                ReverseCounter = bool.Parse(dto.Parameters["ReverseCounter"]),
                DontRemoveSeparators = bool.Parse(dto.Parameters["DontRemoveSeparators"]),
            }),
            _ => throw new NotSupportedException($"Rule {dto.Type} not supported")
        };
    }
}
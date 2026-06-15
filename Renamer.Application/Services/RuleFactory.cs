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
                ModeFrom = dto.Parameters.GetEnum<RemoveModeFrom>("ModeFrom") 
                           ?? throw new ArgumentException("ModeFrom is required"),

                Position = dto.Parameters.GetInt("Position"),
                Separator = dto.Parameters.GetString("Separator"),

                ModeTo = dto.Parameters.GetEnum<RemoveModeTo>("ModeTo") 
                         ?? throw new ArgumentException("ModeTo is required"),

                Count = dto.Parameters.GetInt("Count"),
                SeparatorTo = dto.Parameters.GetString("SeparatorTo"),
                ToTheEnd = dto.Parameters.GetBool("ToTheEnd"),

                SkipExtension = dto.Parameters.GetBool("SkipExtension") ?? false,
                ReverseCounter = dto.Parameters.GetBool("ReverseCounter") ?? false,
                DontRemoveSeparators = dto.Parameters.GetBool("DontRemoveSeparators") ?? false,
            }),

            _ => throw new NotSupportedException($"Rule {dto.Type} not supported")
        };
    }
}
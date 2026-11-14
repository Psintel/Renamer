using Renamer.Application.DTOs;
using Renamer.Application.Interfaces;
using Renamer.Domain.Rules;
using Renamer.Domain.Rules.RemoveRule;

namespace Renamer.Application.Services;

public class RuleFactory : IRuleFactory
{
    public IRenameRule CreateRule(RuleDto dto)
    {
        return dto.Options switch
        {
            RemoveRuleOptions options => new RemoveRule(options),
            
            _ => throw new NotSupportedException($"Options {dto.Options.GetType().Name} are not supported")
        };
    }
}
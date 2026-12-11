using Renamer.Application.DTOs;
using Renamer.Application.Interfaces;
using Renamer.Domain.Rules;

namespace Renamer.Application.Services;

public class RuleFactory : IRuleFactory
{
    /// <summary>
    /// The settings of a rule know their rule: a new kind of the rule does not change
    /// this place.
    /// </summary>
    public IRenameRule CreateRule(RuleDto dto)
    {
        return dto.Options.CreateRule();
    }
}

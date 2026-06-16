using Renamer.Application.DTOs;
using Renamer.Domain.Rules;

namespace Renamer.Application.Interfaces;

public interface IRuleFactory
{
    IRenameRule CreateRule(RuleDto rule);
}
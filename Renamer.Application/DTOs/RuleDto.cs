using Renamer.Domain.Rules;

namespace Renamer.Application.DTOs;

public class RuleDto
{
    public required IRuleOptions Options { get; set; }
    public bool IsEnabled { get; set; }
}
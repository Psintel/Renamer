using System.Text.Json;
using Renamer.Application.DTOs;
using Renamer.Application.Interfaces;
using Renamer.Domain.Rules;
using Renamer.Domain.Rules.RemoveRule;

namespace Renamer.Application.Services;

public class RuleFactory : IRuleFactory
{
    private readonly Dictionary<string, Func<JsonElement, IRenameRule>> _registry;

    public RuleFactory()
    {
        _registry = new()
        {
            { "Remove", CreateRemoveText },
        };
    }
    public IRenameRule CreateRule(RuleDto dto)
    {
        if (!_registry.TryGetValue(dto.Type, out var creator))
            throw new NotSupportedException($"Rule {dto.Type} not registered.");

        return creator(dto.Options);
    }
    private IRenameRule CreateRemoveText(JsonElement options)
    {
        var opts = options.Deserialize<RemoveRuleOptions>()!;
        return new RemoveRule(opts);
    }
}
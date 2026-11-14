
using Renamer.Domain.Enums;
using Renamer.Domain.Models;
using Renamer.Domain.Rules;

namespace Renamer.Domain.Pipeline;

public class RenamePipeline
{
    private readonly IList<IRenameRule> _rules;

    public RenamePipeline(IEnumerable<IRenameRule> rules)
    {
        _rules = rules.ToList();
    }

    public PipelineResult Execute(IEnumerable<RenamingFile> files)
    {
        var results = new List<RenameResult>();

        foreach (var original in files)
        {
            var current = original;
            RuleResult? failure = null;
            bool anySucceeded = false;

            foreach (var rule in _rules)
            {
                var result = rule.Apply(current);

                if (result.Status == RenameStatus.Failed)
                {
                    failure = result;
                    break;
                }

                if (result.Status == RenameStatus.Success)
                    anySucceeded = true;

                current = result.File;
            }

            if (failure is not null)
            {
                results.Add(RenameResult.Failed(
                    original,
                    current,
                    failure.RuleName,
                    failure.Error!));

                continue;
            }

            results.Add(anySucceeded
                ? RenameResult.Success(original, current)
                : RenameResult.Skipped(original, current));
        }

        return new PipelineResult(results);
    }
}

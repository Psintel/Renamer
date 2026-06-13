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

        foreach (var originalFile in files)
        {
            var current = originalFile;

            var ruleErrors = new List<string>();
            var failed = false;

            foreach (var rule in _rules)
            {
                var ruleResult = rule.Apply(current);

                if (ruleResult.Status == RuleExecutionStatus.Failed)
                {
                    ruleErrors.Add($"{rule.Name}: {ruleResult.ErrorMessage}");
                    failed = true;
                    break;
                }

                current = ruleResult.File;
            }

            results.Add(new RenameResult(
                originalFile,
                current,
                failed,
                ruleErrors));
        }

        return new PipelineResult(results);
    }
}
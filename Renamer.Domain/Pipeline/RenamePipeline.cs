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
            RuleResult ruleResult = null;
            
            foreach (var rule in _rules)
            {
                ruleResult = rule.Apply(originalFile);
            }

            results.Add(new RenameResult(
                originalFile,
                ruleResult.File,
                ruleResult));
        }

        return new PipelineResult(results);
    }
}
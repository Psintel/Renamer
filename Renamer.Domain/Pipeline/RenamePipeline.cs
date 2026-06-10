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

        foreach (var file in files)
        {
            var current = file;
            string ruleName = null!;
            
            foreach (var rule in _rules)
            {
                var result = rule.Apply(current);
                current = result.Current;
                ruleName = result.RuleName!;
            }

            results.Add(RenameResult.Success(file, current, ruleName));
        }

        return new PipelineResult(results);
    }
}
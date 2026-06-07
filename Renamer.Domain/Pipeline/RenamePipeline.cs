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

    public IEnumerable<RenameResult> Execute(IEnumerable<RenamingFile> files)
    {
        foreach (var file in files)
        {
            var current = file;

            foreach (var rule in _rules)
            {
                var result = rule.Apply(current);
                current = result.File;
            }

            yield return new RenameResult(file, current);
        }
    }
}
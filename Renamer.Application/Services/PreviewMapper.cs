using Renamer.Application.Models;
using Renamer.Domain.Models;
using Renamer.Domain.Pipeline;

namespace Renamer.Application.Services;

public static class PreviewMapper
{
    
    public static List<PreviewItem> Map(PipelineResult result)
    {
        return result.Results
            .Select(r => new PreviewItem(
                Path.Join(r.Original.Path, r.Original.Name),
                Path.Join(r.Final.Path, r.Final.Name), 
                r.RuleResult.Error.RuleName,
                r.RuleResult.Error.Code,
                r.RuleResult.Error.Message,
                result.Failed,
                result.HasErrors
                ))
            .ToList();
    }
}
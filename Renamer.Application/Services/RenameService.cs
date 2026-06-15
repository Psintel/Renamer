using Renamer.Application.DTOs;
using Renamer.Application.Interfaces;
using Renamer.Application.Models;
using Renamer.Domain.Models;
using Renamer.Domain.Pipeline;

namespace Renamer.Application.Services;

public class RenameService
{
    private readonly IFileSystemService _fileSystem;
    public  RenameService(IFileSystemService fileSystem)
    {
        _fileSystem = fileSystem;
    }

    public PreviewResult Preview(IEnumerable<string> paths, IEnumerable<RuleDto> ruleDtos)
    {
        var rules = ruleDtos.Select(x => RuleFactory.Create(x)).ToList();
        
        var pipeline = new RenamePipeline(rules);
        
        var files = paths.Select(x => new RenamingFile(x)).ToList();
        
        var pipelineResult = pipeline.Execute(files);

        var previewItems = MapToPreviewItems(pipelineResult);

        DetectConflicts(previewItems);
        
        return new PreviewResult(previewItems);
    }

    public void Execute(PreviewResult previewResult)
    {
        if (previewResult is { HasConflicts: false, HasErrors: false })
        {
            foreach (var item in previewResult.Items)
            {
                _fileSystem.Rename(item.OriginalPath, item.NewPath);
            }
        }
    }

    private List<PreviewItem> MapToPreviewItems(PipelineResult result)
    {
        return result.Results
            .Select(r => new PreviewItem(
                Path.Join(r.Original.Path, r.Original.Name),
                Path.Join(r.Final.Path, r.Final.Name), 
                isError: r.IsFailed))
            .ToList();
    }
    private void DetectConflicts(List<PreviewItem> previewItems)
    {
        var duplicates = previewItems.GroupBy(x => x.NewPath).Where(x => x.Count() > 1).SelectMany(x => x);

        foreach (var duplicateItem in duplicates)
        {
            duplicateItem.IsConflict = true;
        }
    }
}
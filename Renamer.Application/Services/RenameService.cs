using Renamer.Application.Interfaces;
using Renamer.Application.Models;
using Renamer.Domain.Models;
using Renamer.Domain.Pipeline;

namespace Renamer.Application.Services;

public class RenameService
{
    private readonly IFileSystemService _fileSystem;
    private readonly IRuleFactory _ruleFactory;
    public  RenameService(IFileSystemService fileSystem, IRuleFactory ruleFactory)
    {
        _fileSystem = fileSystem;
        _ruleFactory = ruleFactory;
    }

    public PreviewResult Preview(RenameRequest request)
    {
        var rules = request.Rules.Select(x => _ruleFactory.CreateRule(x)).ToList();
        
        var pipeline = new RenamePipeline(rules);
        
        var files = request.FilePaths.Select(x => new RenamingFile(x)).ToList();
        
        var pipelineResult = pipeline.Execute(files);

        var previewItems = PreviewMapper.Map(pipelineResult);

        ConflictDetector.Detect(previewItems);
        
        return new PreviewResult(previewItems);
    }

    public async Task<ExecutionResult> Execute(PreviewResult previewResult)
    {
        var renamed = new List<string>();
        var failed = new List<string>();
        foreach (var item in previewResult.Items)
        {
            if (item.IsConflict || item.IsConflict)
            {
                continue;
            }
            else
            {
                try
                {
                    await _fileSystem.RenameAsync(item.OriginalPath, item.NewPath);
                    renamed.Add(item.OriginalPath);
                }
                catch
                {
                    failed.Add(item.OriginalPath);
                }
            }
        }
        return new ExecutionResult(renamed, failed);
    }
}
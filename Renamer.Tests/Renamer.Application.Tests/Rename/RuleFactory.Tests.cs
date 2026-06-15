using Moq;
using Renamer.Application.DTOs;
using Renamer.Application.Interfaces;
using Renamer.Application.Models;
using Renamer.Application.Services;

namespace Renamer.Tests.Renamer.Application.Tests.Rename;

public class RuleFactory_Tests
{
    [Fact]
    public void Execute_ValidFilesAndRulesDtos_SequentiallyGeneratesPreviews()
    {
        var filePaths = new List<string>
        {
            "/home/user/rename",
            "/home/user/file",
        };

        var previewItems = new List<PreviewItem>()
        {
            new PreviewItem("/home/user/rename", "/home/user/name"),
            new PreviewItem("/home/user/file", "/home/user/le"),
        };
        
        var ruleDtos = new List<RuleDto>()
        {
            new RuleDto()
            {
                Type = "Remove",
                Parameters =  new Dictionary<string, string>
                {
                    { "ModeFrom", "Position" },
                    { "Position", "0" },
                    { "ModeTo", "Count" },
                    { "Count", "2" },
                }
            }
        };
        
        var fileSystem = new Mock<IFileSystemService>();
        
        var renameService = new RenameService(fileSystem.Object);
        
        var previewResult = renameService.Preview(filePaths, ruleDtos);
        
        Assert.False(previewResult.HasConflicts);
        Assert.False(previewResult.HasErrors);
        Assert.Equivalent(previewItems, previewResult.Items.ToList());
    }
}
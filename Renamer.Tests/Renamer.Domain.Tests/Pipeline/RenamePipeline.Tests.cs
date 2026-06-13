using Moq;
using Renamer.Domain.Models;
using Renamer.Domain.Pipeline;
using Renamer.Domain.Rules;

namespace Renamer.Tests.Renamer.Domain.Tests.Pipeline;

public class RenamePipeline_Tests
{
    [Fact]
    public void Execute_ValidFilesAndRules_SequentiallyAppliesRules()
    {
        var originalFile = new RenamingFile { Name = "OriginalFile.txt", Path = "/TestPath" };
        var fileAfterRule1 = new RenamingFile { Name = "ChangedFile1.txt", Path = "/TestPath" };
        var fileAfterRule2 = new RenamingFile { Name = "ChangedFile2.txt", Path = "/TestPath" };
        
        var firstRuleMock = new Mock<IRenameRule>();
        firstRuleMock.Setup(m => m.Name).Returns("FirstMockRule");
        
        firstRuleMock
            .Setup(m => m.Apply(originalFile)) 
            .Returns(RuleResult.Success(fileAfterRule1));
        
        var secondRuleMock = new Mock<IRenameRule>();
        secondRuleMock.Setup(m => m.Name).Returns("SecondMockRule");

        secondRuleMock
            .Setup(m => m.Apply(fileAfterRule1)) 
            .Returns(RuleResult.Success(fileAfterRule2));
        
        var rules = new List<IRenameRule>
        {
            firstRuleMock.Object,
            secondRuleMock.Object
        };
        var pipeline = new RenamePipeline(rules);
        var filesToProcess = new List<RenamingFile> { originalFile };
        
        var pipelineResult = pipeline.Execute(filesToProcess);


        Assert.NotNull(pipelineResult);
        Assert.Single(pipelineResult.Results);

        var finalResult = pipelineResult.Results.First();
        
        Assert.Equal("ChangedFile2.txt", finalResult.Final.Name);
        
        firstRuleMock.Verify(m => m.Apply(originalFile), Times.Once);
        secondRuleMock.Verify(m => m.Apply(fileAfterRule1), Times.Once);
    }
}
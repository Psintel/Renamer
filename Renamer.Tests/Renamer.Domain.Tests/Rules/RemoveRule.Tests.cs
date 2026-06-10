using Renamer.Domain.Models;
using Renamer.Domain.Rules.RemoveRule;
using Renamer.Domain.Rules.RemoveRule.Modes;

namespace Renamer.Tests.Renamer.Domain.Tests.Rules;

public class RemoveRule_Tests
{
    private RenamingFile ApplyRule(string fileName, RemoveRuleOptions options)
    {
        var rule = new RemoveRule(options);
        var file = new RenamingFile { Name = fileName, Path = "/dummy/path" };
        return rule.Apply(file).Current;
    }

    [Theory]
    [InlineData("HelloWorld.txt", 0, 5, "World.txt")]
    [InlineData("HelloWorld.txt", 5, 5, "Hello.txt")] 
    public void ModeFromPosition_ModeToCount_RemovesCorrectly(string inputName, int pos, int count, string expected)
    {
        var options = new RemoveRuleOptions
        {
            ModeFrom = RemoveModeFrom.Position,
            Position = pos,
            ModeTo = RemoveModeTo.Count,
            Count = count
        };

        var result = ApplyRule(inputName, options);

        Assert.Equal(expected, result.Name);
    }

    [Fact]
    public void ModeFromPosition_ModeToToTheEnd_RemovesEverythingAfterPosition()
    {
        var options = new RemoveRuleOptions
        {
            ModeFrom = RemoveModeFrom.Position,
            Position = 5,
            ModeTo = RemoveModeTo.ToTheEnd
        };
        
        var result = ApplyRule("HelloWorld", options);
        
        Assert.Equal("Hello", result.Name); 
    }

    [Fact]
    public void ModeFromSeparator_ModeToSeparator_RemovesBetweenSeparators()
    {
        var options = new RemoveRuleOptions
        {
            ModeFrom = RemoveModeFrom.Separator,
            Separator = "[",
            ModeTo = RemoveModeTo.Separator,
            SeparatorTo = "]" 
        };
        
        var result = ApplyRule("File [Draft] v1.txt", options);
        
        Assert.Equal("File  v1.txt", result.Name);
    }

    [Fact]
    public void SkipExtension_True_DoesNotAlterExtension()
    {
        var options = new RemoveRuleOptions
        {
            ModeFrom = RemoveModeFrom.Position,
            Position = 4,
            ModeTo = RemoveModeTo.ToTheEnd,
            SkipExtension = true
        };
        
        var result = ApplyRule("Document.docx", options);
        
        Assert.Equal("Docu.docx", result.Name);
    }

    [Fact]
    public void DontRemoveSeparators_True_LeavesSeparatorsIntact()
    {
        var options = new RemoveRuleOptions
        {
            ModeFrom = RemoveModeFrom.Separator,
            Separator = "(",
            ModeTo = RemoveModeTo.Separator,
            SeparatorTo = ")",
            DontRemoveSeparators = true
        };
        
        var result = ApplyRule("Song (Acoustic).mp3", options);
        
        Assert.Equal("Song ().mp3", result.Name);
    }
}
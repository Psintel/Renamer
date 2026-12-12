using Renamer.Domain.Enums;
using Renamer.Domain.Models;
using Renamer.Domain.Rules.RemoveRule;
using Renamer.Domain.Rules.RemoveRule.Modes;

namespace Renamer.Tests.Renamer.Domain.Tests.Rules;

public class RemoveRule_Tests
{
    private RuleResult ApplyRule(string fileName, RemoveRuleOptions options)
    {
        var rule = new RemoveRule(options);
        var file = new RenamingFile( "/dummy/path", fileName);
        return rule.Apply(file);
    }
    
    [Fact]
    public void PositionGreaterThanName()
    {
        var options = new RemoveRuleOptions
        {
            ModeFrom = RemoveModeFrom.Position,
            Position = 50,
            ModeTo = RemoveModeTo.ToTheEnd,
        };
        var result = ApplyRule("Doc.docx", options);
        
        Assert.Equal(RuleErrorCode.InvalidRange, result.Error!.Code);
        Assert.Equal("Start index is outside the file name", result.Error!.Message);
    }

    [Fact]
    public void SeparatorNotFound()
    {
        var options = new RemoveRuleOptions
        {
            ModeTo = RemoveModeTo.Separator,
            Separator = "[",
            ModeFrom = RemoveModeFrom.Separator,
            SeparatorTo = "]"
        };
        var result = ApplyRule("Document.docx", options);
        
        Assert.Equal(RenameStatus.Skipped, result.Status);
    }
    
    [Fact]
    public void SeparatorIsEmpty()
    {
        var options = new RemoveRuleOptions
        {
            ModeTo = RemoveModeTo.Separator,
            Separator = "",
            ModeFrom = RemoveModeFrom.Separator,
            SeparatorTo = ""
        };
        var result = ApplyRule("Document.docx", options);
        
        Assert.Equal(RuleErrorCode.InvalidSeparator, result.Error!.Code);
        Assert.Equal("Start separator cannot be empty", result.Error!.Message);
    }

    [Fact]
    public void CountLessThanZero()
    {
        var options = new RemoveRuleOptions
        {
            ModeFrom = RemoveModeFrom.Position,
            Position = 5,
            ModeTo = RemoveModeTo.Count,
            Count = -100
        };
        var result = ApplyRule("Document.docx", options);
        
        Assert.Equal(RuleErrorCode.InvalidRange, result.Error!.Code);
        Assert.Equal("Count cannot be negative", result.Error!.Message);
    }

    [Fact]
    public void DeletePositionAndCount()
    {
        var options = new RemoveRuleOptions
        {
            ModeFrom = RemoveModeFrom.Position,
            Position = 5,
            ModeTo = RemoveModeTo.Count,
            Count = 1
        };
        var result = ApplyRule("Document.docx", options);
        
        Assert.Equal("Documnt.docx", result.File.Name);
    }

    [Fact]
    public void DeleteBetweenSeparators()
    {
        var options = new RemoveRuleOptions
        {
            ModeFrom = RemoveModeFrom.Separator,
            Separator = "[",
            ModeTo = RemoveModeTo.Separator,
            SeparatorTo = "]"
        };
        var result = ApplyRule("D[ocum]ent.docx", options);
        
        Assert.Equal("Dent.docx", result.File.Name);
    }

    [Fact]
    public void DeleteToTheEnd()
    {
        var options = new RemoveRuleOptions
        {
            ModeFrom = RemoveModeFrom.Separator,
            Separator = "[",
            ModeTo = RemoveModeTo.ToTheEnd,
        };
        var result = ApplyRule("Docu[ment.docx", options);
        
        Assert.Equal("Docu",  result.File.Name);
    }

    [Fact]
    public void DeleteStringSeparator()
    {
        var options = new RemoveRuleOptions
        {
            ModeFrom = RemoveModeFrom.Separator,
            Separator = "--",
            ModeTo = RemoveModeTo.Separator,
            SeparatorTo = "00"
        };
        var result = ApplyRule("Docu--me00nt.docx", options);
        
        Assert.Equal("Docunt.docx", result.File.Name);
    }

    [Fact]
    public void DeleteWithReverseCounter()
    {
        var options = new RemoveRuleOptions
        {
            ModeFrom = RemoveModeFrom.Separator,
            Separator = "[",
            ModeTo = RemoveModeTo.Separator,
            SeparatorTo = "]",
            ReverseCounter = true
        };
        var result = ApplyRule("Do[cum]en]t.docx", options);
        
        Assert.Equal("Dot.docx", result.File.Name);
    }

    [Fact]
    public void DeleteToTheEndWithoutExtension()
    {
        var options = new RemoveRuleOptions
        {
            ModeFrom = RemoveModeFrom.Position,
            Position = 5,
            ModeTo = RemoveModeTo.ToTheEnd,
            SkipExtension = true
        };
        var result = ApplyRule("Document.docx", options);
        
        Assert.Equal("Docum.docx", result.File.Name);
    }

    [Fact]
    public void CheckCount()
    {
        var options = new RemoveRuleOptions
        {
            ModeFrom = RemoveModeFrom.Position,
            Position = 5,
            ModeTo = RemoveModeTo.Count,
            Count = 0
        };
        var result = ApplyRule("Document.docx", options);
        
        Assert.Equal("Document.docx", result.File.Name);
        Assert.Equal(RenameStatus.Success, result.Status);
    }

    [Fact]
    public void TwinSeparator()
    {
        var options = new RemoveRuleOptions
        {
            ModeFrom = RemoveModeFrom.Separator,
            Separator = "[",
            ModeTo = RemoveModeTo.Separator,
            SeparatorTo = "[",
        };
        var result = ApplyRule("Docum[ajddkaj[ent.docx", options);
        Assert.Equal("Document.docx", result.File.Name);
    }

    [Fact]
    public void EverythingBackwards()
    {
        var options = new RemoveRuleOptions
        {
            ModeFrom = RemoveModeFrom.Separator,
            Separator = "[",
            ModeTo = RemoveModeTo.Separator,
            SeparatorTo = "]",
            ReverseCounter = true
        };
        var result = ApplyRule("Do[cume]nt.docx", options);
        Assert.Equal("Dont.docx", result.File.Name);
        Assert.Equal(RenameStatus.Success, result.Status);
    }

    [Fact]
    public void Semantics()
    {
        var options = new RemoveRuleOptions
        {
            ModeFrom = RemoveModeFrom.Separator,
            Separator = "[",
            ModeTo = RemoveModeTo.Separator,
            SeparatorTo = "]"
        };
        var result = ApplyRule("Do[c[um]e]nt.docx", options);
        Assert.Equal("Doe]nt.docx", result.File.Name);
    }
    [Fact]
    public void SemanticsReverse()
    {
        var options = new RemoveRuleOptions
        {
            ModeFrom = RemoveModeFrom.Separator,
            Separator = "[",
            ModeTo = RemoveModeTo.Separator,
            SeparatorTo = "]",
            ReverseCounter = true
        };
        var result = ApplyRule("Do[c[um]e]nt.docx", options);
        Assert.Equal("Do[cnt.docx", result.File.Name);
    }

    [Fact]
    public void Apply_PositionIsNull_ReturnsFailed()
    {
        var options = new RemoveRuleOptions
        {
            ModeFrom = RemoveModeFrom.Position,
            Position = null,
            ModeTo = RemoveModeTo.Separator,
            SeparatorTo = "[",
        };
        var result = ApplyRule("Do[c[um]e]nt.docx", options);
        Assert.Equal(RenameStatus.Failed, result.Status);
    }

    [Fact]
    public void Apply_CountIsNull_ReturnsFailed()
    {
        var options = new RemoveRuleOptions
        {
            ModeFrom = RemoveModeFrom.Position,
            Position = 1,
            ModeTo = RemoveModeTo.Count,
            Count = null
        };
        var result = ApplyRule("Do[c[um]e]nt.docx", options);
        Assert.Equal(RenameStatus.Failed, result.Status);
    }

    [Fact]
    public void Apply_CountIsGreaterThanTheName_ReturnsFailed()
    {
        var options = new RemoveRuleOptions
        {
            ModeFrom = RemoveModeFrom.Position,
            Position = 0,
            ModeTo = RemoveModeTo.Count,
            Count = 100
        };
        var result = ApplyRule("Document.docx", options);

        Assert.Equal(RenameStatus.Failed, result.Status);
        Assert.Equal(RuleErrorCode.InvalidRange, result.Error!.Code);
        Assert.Equal("End index is outside the valid range", result.Error!.Message);
    }

    [Fact]
    public void Apply_RemovesWholeName_ReturnsFailed()
    {
        var options = new RemoveRuleOptions
        {
            ModeFrom = RemoveModeFrom.Position,
            Position = 0,
            ModeTo = RemoveModeTo.ToTheEnd
        };
        var result = ApplyRule("Document.docx", options);

        Assert.Equal(RenameStatus.Failed, result.Status);
        Assert.Equal(RuleErrorCode.EmptyResult, result.Error!.Code);
    }
}
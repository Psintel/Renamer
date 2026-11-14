using Renamer.Application.Models;
using Renamer.Application.Services;

namespace Renamer.Tests.Renamer.Application.Tests;

public class RenamePlanner_Tests
{
    private static StringComparer _comparer = PathComparison.Comparer;
    private static RenamePlanner planner = new RenamePlanner(_comparer);
    
    [Fact]
    public void SwapValues()
    {
        var operations = new List<RenameOperation>()
        {
            new RenameOperation("/home/pathFile", "/home/file.html"),
            new RenameOperation("/home/file.html", "/home/pathFile")
        };

        var expectedOperations = new List<RenameOperation>()
        {
            new RenameOperation("/home/pathFile", "temp.html"),
            new RenameOperation("/home/file.html", "/home/pathFile"),
            new RenameOperation("temp.html", "/home/file.html")
            
        };
        
        var tempFunc = new Func<string, string>(x => "temp.html");

        var result = planner.BuildPlan(operations, tempFunc);

        var expected = new RenameBatch(expectedOperations, operations.Select(x => x.SourcePath).ToList());
        
        Assert.Equal(expected.Operations, result[0].Operations);
    }
    [Fact]
    public void ChangeValues()
    {
        var operations = new List<RenameOperation>()
        {
            new RenameOperation("/home/pathFile", "/home/file.html"),
            new RenameOperation("/home/file.html", "/home/pathFile2")
        };

        var expectedOperations = new List<RenameOperation>()
        {
            new RenameOperation("/home/file.html", "/home/pathFile2"),
            new RenameOperation("/home/pathFile", "/home/file.html")
        };
        
        var tempFunc = new Func<string, string>(x => "temp.html");

        var result = planner.BuildPlan(operations, tempFunc);

        var expected = new RenameBatch(expectedOperations, operations.Select(x => x.SourcePath).ToList());
        
        Assert.Equal(expected.Operations, result[0].Operations);
    }
    [Fact]
    public void OneBatch()
    {
        var operations = new List<RenameOperation>()
        {
            new RenameOperation("/home/pathFile", "/home/file.html"),
        };

        var expectedOperations = new List<RenameOperation>()
        {
            new RenameOperation("/home/pathFile", "/home/file.html"),
        };
        
        var tempFunc = new Func<string, string>(x => "temp.html");

        var result = planner.BuildPlan(operations, tempFunc);

        var expected = new RenameBatch(expectedOperations, operations.Select(x => x.SourcePath).ToList());
        
        Assert.Single(result);
        Assert.Equal(expected.Operations, result[0].Operations);
    }
    [Fact]
    public void TwoBatches()
    {
        var operations = new List<RenameOperation>()
        {
            new RenameOperation("/home/pathFile", "/home/file.html"),
            new RenameOperation("/home/pathFile2", "/home/file2.html"),
        };

        var expectedOne = new List<RenameOperation>()
        {
            new RenameOperation("/home/pathFile", "/home/file.html")
        };
        var expectedTwo = new List<RenameOperation>()
        {
            new RenameOperation("/home/pathFile2", "/home/file2.html")
        };
        
        var tempFunc = new Func<string, string>(x => "temp.html");

        var result = planner.BuildPlan(operations, tempFunc);

        var expected = new List<RenameBatch>()
        {
            new RenameBatch(expectedOne, new List<string>() { operations[0].SourcePath }),
            new RenameBatch(expectedTwo, new List<string>() { operations[1].SourcePath }),
        };
            
        Assert.Equal(new[] { "/home/pathFile" }, result[0].OriginalPaths);
        Assert.Equal(new[] { "/home/pathFile2" }, result[1].OriginalPaths);
        
        Assert.Collection(result,
            e => Assert.Equal(expected[0].Operations, e.Operations),
            e => Assert.Equal(expected[1].Operations, e.Operations));
    }
    [Fact]
    public void EmptyBatches()
    {
        var operations = new List<RenameOperation>();
        
        var tempFunc = new Func<string, string>(x => "temp.html");

        var result = planner.BuildPlan(operations, tempFunc);
        
        Assert.Empty(result);
    }

    [Fact]
    public void TwoCycles()
    {
        var operations = new List<RenameOperation>()
        {
            new RenameOperation("/home/pathFile", "/home/file.html"),
            new RenameOperation("/home/file.html", "/home/pathFile"),
            new RenameOperation("/home/Document", "/home/Document.docx"),
            new RenameOperation("/home/Document.docx", "/home/Document")
        };

        var expectedOperations = new List<RenameOperation>()
        {
            new RenameOperation("/home/pathFile", "temp.html"),
            new RenameOperation("/home/file.html", "/home/pathFile"),
            new RenameOperation("temp.html", "/home/file.html")
        };

        var expectedOperationsTwo = new List<RenameOperation>()
        {
            new RenameOperation("/home/Document", "temp.html"),
            new RenameOperation("/home/Document.docx", "/home/Document"),
            new RenameOperation("temp.html", "/home/Document.docx"),
        };
        
        var tempFunc = new Func<string, string>(x => "temp.html");

        var result = planner.BuildPlan(operations, tempFunc);

        var expected = new RenameBatch(expectedOperations, new List<string>() { operations[0].SourcePath, operations[1].SourcePath });
        var expectedTwo = new RenameBatch(expectedOperationsTwo, new List<string>() { operations[2].SourcePath, operations[3].SourcePath });
        
        Assert.Equivalent(new[] { "/home/pathFile", "/home/file.html" }, result[0].OriginalPaths);
        Assert.Equivalent(new[] { "/home/Document", "/home/Document.docx" }, result[1].OriginalPaths);
        
        Assert.Collection(result,
            e => Assert.Equal(expected.Operations, e.Operations),
            e => Assert.Equal(expectedTwo.Operations, e.Operations));
    }
    [Fact]
    public void ThreeElementCycle()
    {
        var operations = new List<RenameOperation>()
        {
            new RenameOperation("/home/pathFile", "/home/file.html"),
            new RenameOperation("/home/file.html", "/home/sorrow"),
            new RenameOperation("/home/sorrow", "/home/pathFile")
        };

        var expectedOperations = new List<RenameOperation>()
        {
            new RenameOperation("/home/pathFile", "temp.html"),
            new RenameOperation("/home/sorrow", "/home/pathFile"),
            new RenameOperation("/home/file.html", "/home/sorrow"),
            new RenameOperation("temp.html", "/home/file.html")
        };
        
        var tempFunc = new Func<string, string>(_ => "temp.html");

        var result = planner.BuildPlan(operations, tempFunc);

        var expected = new RenameBatch(expectedOperations, operations.Select(x => x.SourcePath).ToList());
        
        Assert.Equal(expected.Operations, result[0].Operations);
    }
}
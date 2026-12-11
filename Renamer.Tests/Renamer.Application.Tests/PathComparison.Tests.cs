using Renamer.Application.Services;

namespace Renamer.Tests.Renamer.Application.Tests;

public class PathComparison_Tests
{
    [Fact]
    public void TheComparer_IgnoresTheCase_OnWindows()
    {
        var lower = "/photo/case.txt";
        var upper = "/photo/CASE.txt";

        if (OperatingSystem.IsWindows())
        {
            // The disk of Windows does not know the case of the name.
            Assert.True(PathComparison.Comparer.Equals(lower, upper));
        }
        else
        {
            Assert.False(PathComparison.Comparer.Equals(lower, upper));
        }
    }

    [Fact]
    public void FreesName_FollowsTheCaseOfTheDisk()
    {
        var lower = "/photo/a.txt";
        var upper = "/photo/A.txt";

        // The name that the file frees is a name of the disk: on Windows the case of it does
        // not matter, so the name of the file is not freed at all.
        Assert.Equal(
            !OperatingSystem.IsWindows(),
            PathComparison.FreesName(lower, upper));
    }
}

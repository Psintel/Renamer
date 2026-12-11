using System.Globalization;
using Renamer.App.Services;

namespace Renamer.Tests.Renamer.App.Tests;

public class DirectoryTailConverter_Tests
{
    [Fact]
    public void AShortFolder_StaysAsItIs()
    {
        Assert.Equal("/photo", Convert("/photo"));
    }

    [Fact]
    public void ALongFolder_KeepsItsLastTwoParts()
    {
        var result = Convert("/home/user/Documents/Scans/2024");

        Assert.Equal("…/Scans/2024", result);
    }

    [Fact]
    public void AWindowsFolder_KeepsItsLastTwoParts()
    {
        var result = Convert(@"C:\Users\me\Documents\Scans\2024");

        Assert.Equal(@"…\Scans\2024", result);
    }

    [Fact]
    public void AnEmptyFolder_BecomesAnEmptyText()
    {
        Assert.Equal(string.Empty, Convert(string.Empty));
        Assert.Equal(string.Empty, Convert(null));
    }

    private static string Convert(object? value)
        => (string)DirectoryTailConverter.Instance.Convert(
            value,
            typeof(string),
            null,
            CultureInfo.InvariantCulture)!;
}

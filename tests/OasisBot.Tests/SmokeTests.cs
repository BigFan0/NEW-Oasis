using Xunit;

namespace OasisBot.Tests;

public class SmokeTests
{
    [Fact]
    public void RepositoryRootShipsTheAgplLicense()
    {
        var license = File.ReadAllText(Path.Combine(FindRepositoryRoot(), "LICENSE"));

        Assert.Contains("GNU AFFERO GENERAL PUBLIC LICENSE", license);
    }

    private static string FindRepositoryRoot()
    {
        for (DirectoryInfo? dir = new(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            if (File.Exists(Path.Combine(dir.FullName, "OasisBot.sln")))
            {
                return dir.FullName;
            }
        }

        throw new DirectoryNotFoundException($"OasisBot.sln not found above {AppContext.BaseDirectory}.");
    }
}

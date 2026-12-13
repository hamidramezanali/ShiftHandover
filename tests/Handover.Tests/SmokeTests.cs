using System.Diagnostics;

namespace Handover.Tests;

public class SmokeTests
{
    [Fact]
    public void CliRunsAndPrintsUsage()
    {
        var cliProject = Path.Combine(RepoPaths.Root, "src", "Handover.Cli", "Handover.Cli.csproj");

        var startInfo = new ProcessStartInfo("dotnet", $"run --no-launch-profile --project \"{cliProject}\"")
        {
            RedirectStandardOutput = true,
            UseShellExecute = false,
        };

        using var process = Process.Start(startInfo)!;
        var output = process.StandardOutput.ReadToEnd();
        process.WaitForExit();

        Assert.Equal(0, process.ExitCode);
        Assert.Contains("Usage:", output);
    }
}

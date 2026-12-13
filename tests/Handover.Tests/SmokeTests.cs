using System.Diagnostics;

namespace Handover.Tests;

public class SmokeTests
{
    [Fact]
    public void CliRunsAndPrintsUsage()
    {
        var cliAssembly = typeof(Handover.Cli.LlmSettings).Assembly.Location;

        var startInfo = new ProcessStartInfo("dotnet", $"\"{cliAssembly}\"")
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

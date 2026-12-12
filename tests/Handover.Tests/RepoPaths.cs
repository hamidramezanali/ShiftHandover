namespace Handover.Tests;

internal static class RepoPaths
{
    public static string Root { get; } = FindRepoRoot();

    public static string CasesDirectory => Path.Combine(Root, "data", "cases");

    private static string FindRepoRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "Handover.sln")))
        {
            directory = directory.Parent;
        }

        return directory?.FullName ?? throw new InvalidOperationException("Handover.sln not found above the test output.");
    }
}

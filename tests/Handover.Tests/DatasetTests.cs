using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace Handover.Tests;

public class DatasetTests
{
    private static readonly string[] ValidComplexity = ["simple", "medium", "complex"];
    private static readonly Regex TimestampedLine = new(@"^\d{4}-\d{2}-\d{2} \d{2}:\d{2} \S", RegexOptions.Compiled);
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        ReadCommentHandling = JsonCommentHandling.Skip,
    };

    public static IEnumerable<object[]> CaseFolders() =>
        Directory.Exists(RepoPaths.CasesDirectory)
            ? Directory.GetDirectories(RepoPaths.CasesDirectory).OrderBy(d => d).Select(d => (object[])[Path.GetFileName(d)])
            : [];

    [Fact]
    public void DatasetHasAtLeastTwelveCases()
    {
        Assert.True(LoadAll().Count >= 12, "Expected at least 12 synthetic case folders.");
    }

    [Fact]
    public void DatasetHasAtLeastTenCasesWithFlaggedValues()
    {
        Assert.True(LoadAll().Count(c => c.MustFlag.Length > 0) >= 10);
    }

    [Fact]
    public void DatasetCoversAllComplexityLevels()
    {
        var levels = LoadAll().Select(c => c.Complexity).ToHashSet();
        Assert.Superset(new HashSet<string>(ValidComplexity), levels);
    }

    [Theory]
    [MemberData(nameof(CaseFolders))]
    public void CaseHasValidFilesAndContract(string folderName)
    {
        var folder = Path.Combine(RepoPaths.CasesDirectory, folderName);
        var notesPath = Path.Combine(folder, "notes.txt");
        var expectedPath = Path.Combine(folder, "expected.json");

        Assert.True(File.Exists(notesPath), $"Missing {notesPath}");
        Assert.True(File.Exists(expectedPath), $"Missing {expectedPath}");

        var expected = JsonSerializer.Deserialize<Case>(File.ReadAllText(expectedPath), JsonOptions)
            ?? throw new InvalidDataException($"Could not parse {expectedPath}");
        var notes = File.ReadAllText(notesPath);

        Assert.Equal(folderName, expected.Id);
        Assert.Contains(expected.Complexity, ValidComplexity);
        Assert.Equal(expected.MustFlag.Length == 0, expected.IsControl);
        Assert.NotEmpty(expected.RequiredSections);

        foreach (var line in notes.Split('\n', StringSplitOptions.RemoveEmptyEntries))
        {
            Assert.Matches(TimestampedLine, line.TrimEnd('\r'));
        }

        foreach (var value in expected.MustFlag.Concat(expected.MustInclude))
        {
            Assert.Contains(value, notes);
        }
    }

    private static List<Case> LoadAll() =>
        Directory.GetDirectories(RepoPaths.CasesDirectory)
            .Select(d => JsonSerializer.Deserialize<Case>(File.ReadAllText(Path.Combine(d, "expected.json")), JsonOptions)!)
            .ToList();

    private sealed record Case(
        string Id,
        string Complexity,
        bool IsControl,
        string[] RequiredSections,
        string[] MustFlag,
        string[] MustInclude,
        string[] MustNotInclude);
}

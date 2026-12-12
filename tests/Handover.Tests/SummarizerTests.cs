using Handover.Core;

namespace Handover.Tests;

public class SummarizerTests
{
    [Fact]
    public void ParserSortsByTimeAndSkipsBlankLines()
    {
        var notes = ShiftNoteParser.Parse(
        [
            "2026-12-10 12:00 Later note",
            "",
            "2026-12-10 06:00 Earlier note",
        ]);

        Assert.Equal(2, notes.Count);
        Assert.Equal("Earlier note", notes[0].Text);
        Assert.Equal("Later note", notes[1].Text);
    }

    [Fact]
    public void ParserRejectsLineWithoutTimestamp()
    {
        Assert.Throws<FormatException>(() => ShiftNoteParser.Parse(["BP 120/80 no timestamp"]));
    }

    [Fact]
    public async Task AbnormalMeasurementStaysInStatusEvenWhenMedicationIsGiven()
    {
        var notes = ShiftNoteParser.Parse(["2026-12-10 14:30 Amlodipine 5 mg given, BP 182/98 at rest"]);

        var summary = await new RuleBasedSummarizer().SummarizeAsync(notes);

        Assert.Contains(summary.Status, line => line.Contains("BP 182/98 at rest", StringComparison.Ordinal));
        Assert.Single(summary.MedicationGiven);
    }

    [Fact]
    public async Task EmptyNotesRenderAllSectionsAsNoneDocumented()
    {
        var summary = await new RuleBasedSummarizer().SummarizeAsync([]);

        var rendered = summary.Render();

        Assert.Equal(4, rendered.Split("- None documented.").Length - 1);
        Assert.Contains("## Medication given", rendered, StringComparison.Ordinal);
    }

    [Fact]
    public async Task RuleBasedBaselinePassesEveryChecklistOnAllCases()
    {
        var cases = EvalRunner.LoadCases(RepoPaths.CasesDirectory);

        var results = await EvalRunner.RunAsync(new RuleBasedSummarizer(), cases);

        var failures = results
            .SelectMany(r => r.Checks.Where(c => !c.Passed).Select(c => $"{r.Case.Contract.Id}: {c.Name}"))
            .ToList();
        Assert.Empty(failures);
    }
}

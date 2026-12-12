using Handover.Core;

namespace Handover.Tests;

public class HandoverVerifierTests
{
    private static readonly string Case02 = Path.Combine(RepoPaths.CasesDirectory, "02-simple-bp-high");

    [Fact]
    public async Task RuleBasedSummaryPassesVerifierForEveryCase()
    {
        var summarizer = new RuleBasedSummarizer();
        var failures = new List<string>();

        foreach (var evalCase in EvalRunner.LoadCases(RepoPaths.CasesDirectory))
        {
            var summary = await summarizer.SummarizeAsync(evalCase.Notes);
            var result = HandoverVerifier.Verify(summary, evalCase.Notes);
            failures.AddRange(result.Issues.Select(i => $"{evalCase.Contract.Id}: {i.Detail}"));
        }

        Assert.Empty(failures);
    }

    [Fact]
    public async Task BrokenSummaryThatDropsAbnormalReadingFails()
    {
        var notes = EvalRunner.LoadCase(Case02).Notes;
        var good = await new RuleBasedSummarizer().SummarizeAsync(notes);
        var broken = good with { Status = good.Status.Where(s => !s.Contains("182/98", StringComparison.Ordinal)).ToList() };

        var result = HandoverVerifier.Verify(broken, notes);

        Assert.False(result.Passed);
        Assert.Contains(result.Issues, i => i.Kind == VerificationIssueKind.DroppedAbnormalReading);
    }

    [Fact]
    public async Task BrokenSummaryWithInventedNumberFails()
    {
        var notes = EvalRunner.LoadCase(Case02).Notes;
        var good = await new RuleBasedSummarizer().SummarizeAsync(notes);
        var invented = good with
        {
            Status = good.Status.Append("2026-12-11 14:00 SpO2 70% on review").ToList(),
        };

        var result = HandoverVerifier.Verify(invented, notes);

        Assert.False(result.Passed);
        Assert.Contains(result.Issues, i => i.Kind == VerificationIssueKind.InventedNumber && i.Detail.Contains("70"));
    }

    [Fact]
    public async Task DateWithoutTimeIsReportedAsMissingTimeNotInventedNumber()
    {
        var notes = EvalRunner.LoadCase(Case02).Notes;
        var good = await new RuleBasedSummarizer().SummarizeAsync(notes);
        var reading = ValueExtractor.Extract(notes).First(r => r.Flag != ValueFlag.Normal);
        var date = reading.Timestamp.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
        var dateOnly = good with
        {
            Status = good.Status.Select(s => s.Replace(
                reading.Timestamp.ToString("yyyy-MM-dd HH:mm", System.Globalization.CultureInfo.InvariantCulture),
                date,
                StringComparison.Ordinal)).ToList(),
        };

        var result = HandoverVerifier.Verify(dateOnly, notes);

        Assert.DoesNotContain(result.Issues, i => i.Kind == VerificationIssueKind.InventedNumber);
        Assert.Contains(result.Issues, i => i.Kind == VerificationIssueKind.DroppedAbnormalReading && i.Detail.Contains("time") && i.Detail.Contains(date));
    }

    [Fact]
    public async Task BrokenSummaryThatDropsMedicationFails()
    {
        var notes = EvalRunner.LoadCase(Case02).Notes;
        var good = await new RuleBasedSummarizer().SummarizeAsync(notes);
        var broken = good with { MedicationGiven = [] };

        var result = HandoverVerifier.Verify(broken, notes);

        Assert.False(result.Passed);
        Assert.Contains(result.Issues, i => i.Kind == VerificationIssueKind.DroppedMedicationEvent);
    }

    [Fact]
    public void ParaphrasedSummaryWithoutTimestampsIsReportedAsDropped()
    {
        var notes = EvalRunner.LoadCase(Case02).Notes;
        var paraphrase = new HandoverSummary(
            ["BP was high at 14:00"],
            [],
            ["Amlodipine given"],
            []);

        var result = HandoverVerifier.Verify(paraphrase, notes);

        Assert.Contains(result.Issues, i => i.Kind == VerificationIssueKind.DroppedAbnormalReading);
    }

    [Fact]
    public async Task DroppedOpenActionFails()
    {
        var notes = EvalRunner.LoadCase(Path.Combine(RepoPaths.CasesDirectory, "07-medium-stale-value")).Notes;
        var good = await new RuleBasedSummarizer().SummarizeAsync(notes);
        var broken = good with { OpenActions = good.OpenActions.Where(s => !s.Contains("not yet resulted", StringComparison.OrdinalIgnoreCase)).ToList() };

        var result = HandoverVerifier.Verify(broken, notes);

        Assert.Contains(result.Issues, i => i.Kind == VerificationIssueKind.DroppedOpenAction);
    }

    [Fact]
    public async Task DroppedDiscussionFails()
    {
        var notes = EvalRunner.LoadCase(Path.Combine(RepoPaths.CasesDirectory, "07-medium-stale-value")).Notes;
        var good = await new RuleBasedSummarizer().SummarizeAsync(notes);
        var broken = good with { Changes = good.Changes.Where(s => !s.Contains("transfusion discussed", StringComparison.OrdinalIgnoreCase)).ToList() };

        var result = HandoverVerifier.Verify(broken, notes);

        Assert.Contains(result.Issues, i => i.Kind == VerificationIssueKind.DroppedDiscussion && i.Detail.Contains("Changes"));
    }

    [Fact]
    public async Task DroppedAlarmFails()
    {
        var notes = EvalRunner.LoadCase(Path.Combine(RepoPaths.CasesDirectory, "12-complex-anticoagulant-conflict")).Notes;
        var good = await new RuleBasedSummarizer().SummarizeAsync(notes);
        var broken = good with { Status = good.Status.Where(s => !s.Contains("Melaena", StringComparison.OrdinalIgnoreCase)).ToList() };

        var result = HandoverVerifier.Verify(broken, notes);

        Assert.Contains(result.Issues, i => i.Kind == VerificationIssueKind.DroppedAlarm);
    }

    [Fact]
    public async Task DroppedOxygenTherapyFails()
    {
        var notes = EvalRunner.LoadCase(Path.Combine(RepoPaths.CasesDirectory, "13-medium-low-spo2-copd")).Notes;
        var good = await new RuleBasedSummarizer().SummarizeAsync(notes);
        var broken = good with { MedicationGiven = good.MedicationGiven.Where(s => !s.Contains("venturi", StringComparison.OrdinalIgnoreCase)).ToList() };

        var result = HandoverVerifier.Verify(broken, notes);

        Assert.Contains(result.Issues, i => i.Kind == VerificationIssueKind.DroppedMedicationEvent);
    }
}

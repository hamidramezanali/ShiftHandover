using Handover.Core;

namespace Handover.Tests;

public class RuleBasedRulesTests
{
    private static readonly DateTime At = new(2026, 12, 11, 14, 0, 0);

    [Fact]
    public async Task CompletedReviewIsNotAnOpenAction()
    {
        var summary = await new RuleBasedSummarizer().SummarizeAsync([new ShiftNote(At, "Result reviewed by registrar")]);

        Assert.Empty(summary.OpenActions);
    }

    [Fact]
    public async Task GlucoseReadingIsNotMedication()
    {
        var summary = await new RuleBasedSummarizer().SummarizeAsync([new ShiftNote(At, "CGM glucose 5.8 mmol/L")]);

        Assert.Empty(summary.MedicationGiven);
    }

    [Fact]
    public void ClinicalTermsLoadsAllFifteenThresholds()
    {
        Assert.Equal(15, ClinicalTerms.Default.Thresholds.Count);
    }

    [Fact]
    public async Task DiscussionIsRoutedToChanges()
    {
        var summary = await new RuleBasedSummarizer().SummarizeAsync([new ShiftNote(At, "Transfusion discussed with registrar")]);

        Assert.Single(summary.Changes);
    }

    [Fact]
    public async Task InRangeReadingWithDigitsIsNotForcedToStatus()
    {
        var note = new ShiftNote(At, "Pain 3/10 settled after rest and fluids");
        var summary = await new RuleBasedSummarizer().SummarizeAsync([note, new ShiftNote(At.AddHours(1), "Settled")]);

        Assert.DoesNotContain(summary.Status, s => s.Contains("Pain 3/10", StringComparison.Ordinal));
    }
}

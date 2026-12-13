using Handover.Core;

namespace Handover.Tests;

public class SourceValuePreservationTests
{
    private static readonly DateTime At = new(2026, 12, 11, 8, 0, 0);
    private static HandoverSummary Empty => new([], [], [], []);

    [Theory]
    [InlineData("BP 118/74")]
    [InlineData("BP 182/98, repeated 170/96 after 15 min")]
    [InlineData("Amlodipine 5 mg given")]
    [InlineData("Unknown measurement ABC = -0.75 unusual-units")]
    [InlineData("Pain 3/10, fluids 250 mL")]
    [InlineData("SpO2 88%, later 96%")]
    public void EveryNumericNoteIsPreservedWithoutThresholds(string text)
    {
        ShiftNote[] notes = [new(At, text)];
        var summary = SourceValuePreserver.Attach(Empty, notes);
        Assert.Equal(new[] { notes[0].Display }, summary.SourceValues);
        Assert.Contains("## Source values — preserved", summary.Render());
        Assert.Contains(notes[0].Display, summary.Render());
    }

    [Fact]
    public void TimestampAloneDoesNotMakeANoteNumeric()
    {
        Assert.Empty(SourceValuePreserver.Extract([new(At, "Patient comfortable.")]));
    }

    [Fact]
    public void OrderDuplicateNotesAndOriginalTextArePreserved()
    {
        ShiftNote[] notes = [new(At, "Dose 5 mg"), new(At, "Dose 5 mg"), new(At.AddHours(1), "Dose 10 mg")];
        Assert.Equal(notes.Select(n => n.Display), SourceValuePreserver.Extract(notes));
    }

    [Theory]
    [InlineData("missing")]
    [InlineData("changed")]
    [InlineData("wrong-time")]
    [InlineData("extra")]
    [InlineData("wrong-unit")]
    public async Task VerifierRejectsCorruptedSourceBlock(string corruption)
    {
        ShiftNote[] notes = [new(At, "Amlodipine 5 mg given")];
        var good = await new RuleBasedSummarizer().SummarizeAsync(notes);
        var source = good.SourceValues[0];
        var broken = good with { SourceValues = corruption switch
        {
            "missing" => [],
            "changed" => [source.Replace("5 mg", "10 mg")],
            "wrong-time" => [source.Replace("08:00", "09:00")],
            "extra" => [source, "2026-12-11 08:00 Invented 99 mg"],
            _ => [source.Replace("mg", "g")],
        }};
        Assert.Contains(HandoverVerifier.Verify(broken, notes).Issues,
            issue => issue.Kind == VerificationIssueKind.ChangedSourceValues);
        Assert.True(HandoverVerifier.Verify(good, notes).Passed);
    }

    [Theory]
    [InlineData("accepted")]
    [InlineData("rejected")]
    [InlineData("unavailable")]
    public async Task AcceptedAiRejectedAiAndUnavailableProviderAllPreserveValues(string scenario)
    {
        // Mock only: the AI response omits all source values.
        ShiftNote[] notes = [new(At, "Unknown measurement 12.34 units"),
            new(At.AddHours(1), "Repeated 170/96 after 15 min")];
        var number = scenario == "rejected" ? " Invented 99999" : "";
        using var client = new MockChatClient(() =>
            "{\"status\":[\"2026-12-11 08:00 Comfortable." + number
            + "\"],\"changes\":[],\"medication_given\":[],\"open_actions\":[]}");
        IHandoverSummarizer primary = scenario == "unavailable"
            ? new UnavailableSummarizer("Simulated outage")
            : new LlmSummarizer(client, "test prompt", "llm:mock");
        // The repeat note needs an Open actions timestamp for the unrelated pending check.
        if (scenario == "accepted")
            notes = [notes[0], new(At.AddHours(1), "Unlabelled 170/96 after 15 min")];
        var outcome = await new GatedSummarizer(primary, new RuleBasedSummarizer()).SummarizeAsync(notes);
        Assert.Equal(scenario == "accepted" ? "llm:mock" : "rule-based", outcome.Source);
        Assert.Equal(notes.Select(n => n.Display), outcome.Summary.SourceValues);
        Assert.Contains("Source values — preserved", outcome.Summary.Render());
        Assert.DoesNotContain(HandoverVerifier.Verify(outcome.Summary, notes).Issues,
            issue => issue.Kind == VerificationIssueKind.ChangedSourceValues);
    }

    [Fact]
    public async Task OfflinePathAlsoPreservesAllNumericNotes()
    {
        ShiftNote[] notes = [new(At, "Pain 3/10 settled after fluids"), new(At.AddHours(1), "Resting")];
        var summary = await new RuleBasedSummarizer().SummarizeAsync(notes);
        Assert.Equal(new[] { notes[0].Display }, summary.SourceValues);
    }
}

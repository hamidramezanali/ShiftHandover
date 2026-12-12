using System.Text.Json;
using Handover.Core;
using Microsoft.Extensions.AI;

namespace Handover.Tests;

/// <summary>Test double (mock), not a real model. Returns a canned reply or throws.</summary>
internal sealed class MockChatClient(Func<string> respond) : IChatClient
{
    public ChatClientMetadata Metadata { get; } = new("mock");

    public Task<ChatResponse> GetResponseAsync(IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default) =>
        Task.FromResult(new ChatResponse(new ChatMessage(ChatRole.Assistant, respond())));

    public IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default) =>
        throw new NotSupportedException();

    public object? GetService(Type serviceType, object? serviceKey = null) => null;

    public void Dispose()
    {
    }
}

public class LlmSummarizerTests
{
    private static readonly string Case02 = Path.Combine(RepoPaths.CasesDirectory, "02-simple-bp-high");
    private const string Prompt = "test prompt";

    [Fact]
    public async Task ValidModelOutputIsUsedWithoutFallback()
    {
        var notes = EvalRunner.LoadCase(Case02).Notes;
        var json = ToJson(await new RuleBasedSummarizer().SummarizeAsync(notes));
        var gated = BuildGate(new MockChatClient(() => json));

        var outcome = await gated.SummarizeAsync(notes);

        Assert.Equal("llm:mock", outcome.Source);
        Assert.Null(outcome.FallbackReason);
    }

    [Fact]
    public async Task DraftThatDropsAbnormalValueFallsBackWithReason()
    {
        var notes = EvalRunner.LoadCase(Case02).Notes;
        var good = await new RuleBasedSummarizer().SummarizeAsync(notes);
        var json = ToJson(good with { Status = good.Status.Where(s => !s.Contains("182/98", StringComparison.Ordinal)).ToList() });
        var gated = BuildGate(new MockChatClient(() => json));

        var outcome = await gated.SummarizeAsync(notes);

        Assert.Equal("rule-based", outcome.Source);
        Assert.NotNull(outcome.FallbackReason);
        Assert.Contains("rejected by verifier", outcome.FallbackReason);
        Assert.Contains("182/98", outcome.FallbackReason);
    }

    [Fact]
    public async Task MalformedJsonFallsBackWithReason()
    {
        var notes = EvalRunner.LoadCase(Case02).Notes;
        var gated = BuildGate(new MockChatClient(() => "not json at all"));

        var outcome = await gated.SummarizeAsync(notes);

        Assert.Equal("rule-based", outcome.Source);
        Assert.Contains("failed", outcome.FallbackReason);
    }

    [Fact]
    public async Task ClientExceptionFallsBackWithReason()
    {
        var notes = EvalRunner.LoadCase(Case02).Notes;
        var gated = BuildGate(new MockChatClient(() => throw new HttpRequestException("simulated outage")));

        var outcome = await gated.SummarizeAsync(notes);

        Assert.Equal("rule-based", outcome.Source);
        Assert.Contains("simulated outage", outcome.FallbackReason);
    }

    [Fact]
    public async Task MissingKeyFallsBackWithReason()
    {
        var notes = EvalRunner.LoadCase(Case02).Notes;
        var gated = new GatedSummarizer(
            new UnavailableSummarizer("OPENAI_API_KEY is not set"),
            new RuleBasedSummarizer());

        var outcome = await gated.SummarizeAsync(notes);

        Assert.Equal("rule-based", outcome.Source);
        Assert.Contains("OPENAI_API_KEY is not set", outcome.FallbackReason);
    }

    [Fact]
    public async Task RetryWithVerifierFeedbackRecoversFromBadDraft()
    {
        var notes = EvalRunner.LoadCase(Case02).Notes;
        var good = await new RuleBasedSummarizer().SummarizeAsync(notes);
        var bad = ToJson(good with { Status = good.Status.Where(s => !s.Contains("182/98", StringComparison.Ordinal)).ToList() });
        var replies = new Queue<string>([bad, ToJson(good)]);
        var gated = BuildGate(new MockChatClient(() => replies.Dequeue()));

        var outcome = await gated.SummarizeAsync(notes);

        Assert.Equal("llm:mock", outcome.Source);
        Assert.Null(outcome.FallbackReason);
        Assert.Equal(2, outcome.Attempts);
    }

    [Fact]
    public async Task RetryThatStillFailsFallsBackAfterTwoAttempts()
    {
        var notes = EvalRunner.LoadCase(Case02).Notes;
        var good = await new RuleBasedSummarizer().SummarizeAsync(notes);
        var bad = ToJson(good with { Status = good.Status.Where(s => !s.Contains("182/98", StringComparison.Ordinal)).ToList() });
        var gated = BuildGate(new MockChatClient(() => bad));

        var outcome = await gated.SummarizeAsync(notes);

        Assert.Equal("rule-based", outcome.Source);
        Assert.Equal(2, outcome.Attempts);
        Assert.Contains("rejected by verifier", outcome.FallbackReason);
    }

    private static GatedSummarizer BuildGate(IChatClient client) =>
        new(new LlmSummarizer(client, Prompt, "llm:mock"), new RuleBasedSummarizer());

    private static string ToJson(HandoverSummary summary) =>
        JsonSerializer.Serialize(new Dictionary<string, string[]>
        {
            ["status"] = summary.Status.ToArray(),
            ["changes"] = summary.Changes.ToArray(),
            ["medication_given"] = summary.MedicationGiven.ToArray(),
            ["open_actions"] = summary.OpenActions.ToArray(),
        });
}

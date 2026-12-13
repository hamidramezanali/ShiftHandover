namespace Handover.Core;

/// <summary>
/// Stands in for a primary summarizer that cannot run (for example, no API key).
/// <see cref="GatedSummarizer"/> records the failure and falls back.
/// </summary>
public sealed class UnavailableSummarizer(string reason) : IHandoverSummarizer
{
    public string Name => "llm";
    public string Reason { get; } = reason;

    public Task<HandoverSummary> SummarizeAsync(IReadOnlyList<ShiftNote> notes, CancellationToken cancellationToken = default) =>
        throw new InvalidOperationException(Reason);
}

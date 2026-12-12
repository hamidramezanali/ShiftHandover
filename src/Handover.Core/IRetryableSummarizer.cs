namespace Handover.Core;

/// <summary>
/// A summarizer that can take the verifier's complaints about its previous draft
/// and try again.
/// </summary>
public interface IRetryableSummarizer : IHandoverSummarizer
{
    Task<HandoverSummary> SummarizeWithFeedbackAsync(
        IReadOnlyList<ShiftNote> notes,
        IReadOnlyList<string> feedback,
        CancellationToken cancellationToken = default);
}

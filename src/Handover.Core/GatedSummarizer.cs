namespace Handover.Core;

public sealed record SummaryOutcome(HandoverSummary Summary, string Source, string? FallbackReason, int Attempts);

/// <summary>
/// Runs a primary summarizer and keeps its draft only if <see cref="HandoverVerifier"/>
/// passes it. A rejected draft is retried with the verifier's complaints when the
/// primary supports feedback. Otherwise, or if the primary throws, the fallback is
/// used and the reason is recorded.
/// </summary>
public sealed class GatedSummarizer(IHandoverSummarizer primary, IHandoverSummarizer fallback, int maxRetries = 1)
{
    private const int MaxReasonIssues = 3;

    public async Task<SummaryOutcome> SummarizeAsync(IReadOnlyList<ShiftNote> notes, CancellationToken cancellationToken = default)
    {
        string reason;
        var attempts = 0;
        IReadOnlyList<string> feedback = [];
        while (true)
        {
            attempts++;
            try
            {
                var draft = feedback.Count > 0 && primary is IRetryableSummarizer retryable
                    ? await retryable.SummarizeWithFeedbackAsync(notes, feedback, cancellationToken)
                    : await primary.SummarizeAsync(notes, cancellationToken);
                draft = SourceValuePreserver.Attach(draft, notes);
                var verification = HandoverVerifier.Verify(draft, notes);
                if (verification.Passed)
                {
                    return new SummaryOutcome(draft, primary.Name, null, attempts);
                }

                var shown = string.Join("; ", verification.Issues.Take(MaxReasonIssues).Select(i => i.Detail));
                var more = verification.Issues.Count > MaxReasonIssues ? $" (+{verification.Issues.Count - MaxReasonIssues} more)" : string.Empty;
                reason = $"{primary.Name} draft rejected by verifier: {shown}{more}";

                if (attempts > maxRetries || primary is not IRetryableSummarizer)
                {
                    break;
                }

                feedback = verification.Issues.Select(i => i.Detail).ToList();
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                reason = $"{primary.Name} failed: {ex.Message}";
                break;
            }
        }

        var fallbackSummary = SourceValuePreserver.Attach(
            await fallback.SummarizeAsync(notes, cancellationToken), notes);
        return new SummaryOutcome(fallbackSummary, fallback.Name, reason, attempts);
    }
}

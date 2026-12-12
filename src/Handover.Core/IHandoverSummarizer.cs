namespace Handover.Core;

public interface IHandoverSummarizer
{
    string Name { get; }

    Task<HandoverSummary> SummarizeAsync(IReadOnlyList<ShiftNote> notes, CancellationToken cancellationToken = default);
}

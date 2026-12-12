using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.AI;

namespace Handover.Core;

/// <summary>
/// Summarizer backed by any <see cref="IChatClient"/>. The model returns JSON in
/// the same four sections as <see cref="HandoverSummary"/>, which keeps the
/// output checkable by <see cref="HandoverVerifier"/>.
/// </summary>
public sealed class LlmSummarizer(IChatClient client, string systemPrompt, string name) : IRetryableSummarizer
{
    public string Name { get; } = name;

    public Task<HandoverSummary> SummarizeAsync(IReadOnlyList<ShiftNote> notes, CancellationToken cancellationToken = default) =>
        SummarizeWithFeedbackAsync(notes, [], cancellationToken);

    public async Task<HandoverSummary> SummarizeWithFeedbackAsync(
        IReadOnlyList<ShiftNote> notes,
        IReadOnlyList<string> feedback,
        CancellationToken cancellationToken = default)
    {
        var messages = new List<ChatMessage>
        {
            new(ChatRole.System, systemPrompt),
            new(ChatRole.User, string.Join(Environment.NewLine, notes.Select(n => n.Display))),
        };

        if (feedback.Count > 0)
        {
            var list = string.Join(Environment.NewLine, feedback.Select(f => $"- {f}"));
            messages.Add(new ChatMessage(ChatRole.User,
                "Your previous draft failed these checks:" + Environment.NewLine + list + Environment.NewLine +
                "Return the complete JSON again with every item fixed. Do not drop any abnormal value, alarm, medication event, or open item."));
        }

        var options = new ChatOptions
        {
            Temperature = 0,
            ResponseFormat = ChatResponseFormat.ForJsonSchema<LlmDraft>(),
        };

        var response = await client.GetResponseAsync(messages, options, cancellationToken);
        var draft = JsonSerializer.Deserialize<LlmDraft>(response.Text)
            ?? throw new InvalidDataException("The model returned no structured summary.");
        return new HandoverSummary(
            draft.Status ?? [],
            draft.Changes ?? [],
            draft.MedicationGiven ?? [],
            draft.OpenActions ?? []);
    }

    private sealed record LlmDraft(
        [property: JsonPropertyName("status")] string[]? Status,
        [property: JsonPropertyName("changes")] string[]? Changes,
        [property: JsonPropertyName("medication_given")] string[]? MedicationGiven,
        [property: JsonPropertyName("open_actions")] string[]? OpenActions);
}

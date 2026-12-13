namespace Handover.Core;

/// <summary>Copies every digit-containing source note, independent of clinical thresholds.</summary>
public static class SourceValuePreserver
{
    // Test Text, not Display: timestamp digits must not select every note.
    public static IReadOnlyList<string> Extract(IReadOnlyList<ShiftNote> notes) =>
        notes.Where(note => note.Text.Any(char.IsDigit)).Select(note => note.Display).ToArray();

    public static HandoverSummary Attach(HandoverSummary summary, IReadOnlyList<ShiftNote> notes) =>
        summary with { SourceValues = Extract(notes) };
}

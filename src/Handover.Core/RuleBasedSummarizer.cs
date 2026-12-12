using System.Text.RegularExpressions;

namespace Handover.Core;

/// <summary>
/// Offline baseline. Keyword rules decide the sections. A note can appear in
/// more than one section. Any note with a threshold-flagged value or an alarm word
/// also goes to Status, so abnormal values are never dropped. Discussions and
/// decisions go to Changes.
/// </summary>
public sealed partial class RuleBasedSummarizer : IHandoverSummarizer
{
    public string Name => "rule-based";

    private static readonly Regex AbnormalWords = WordStart(
        "nephrotox", "melaena", "bleed", "bright red", "drowsy", "dizz", "pale", "clammy",
        "suspected", "falling", "rising", "alarm", "high", "low", "decline", "hypo", "sepsis");

    private static readonly Regex ChangeWords = WordStart(
        "started", "held", "stopped", "increased", "reduced", "changed", "new", "transfusion");

    private static readonly Regex MedicationWords = WordStart(
        "given", "administered", "mg", "insulin", "antibiotic", "fluids", "nebulis", "oxygen",
        "enoxaparin", "warfarin", "amlodipine", "paracetamol", "ibuprofen", "gentamicin",
        "clarithromycin", "spironolactone", "dose");

    // "review(?!ed)" keeps a completed review ("reviewed") out of Open actions.
    private static readonly Regex OpenWords = WordStart(
        "review(?!ed)", "to check", "to be", "pending", "ordered", "requested", "asked", "called",
        "discussed", "awaiting", "reviewing", "repeat", "to follow");

    public Task<HandoverSummary> SummarizeAsync(IReadOnlyList<ShiftNote> notes, CancellationToken cancellationToken = default)
    {
        var status = new List<string>();
        var changes = new List<string>();
        var medication = new List<string>();
        var open = new List<string>();

        for (var i = 0; i < notes.Count; i++)
        {
            var note = notes[i];
            var text = note.Text;
            var isLatest = i == notes.Count - 1;

            var isChange = ChangeWords.IsMatch(text) || ClinicalTerms.Default.DiscussionTerms.IsMatch(text);
            var isMedication = MedicationWords.IsMatch(text) || ClinicalTerms.Default.MedicationEvent.IsMatch(text);
            var isOpen = OpenWords.IsMatch(text) || ClinicalTerms.Default.PendingTerms.IsMatch(text);
            var isAbnormal = ValueExtractor.Extract([note]).Any(r => r.Flag != ValueFlag.Normal)
                || AbnormalWords.IsMatch(text)
                || ClinicalTerms.Default.AlarmTerms.IsMatch(text);

            if (isChange)
            {
                changes.Add(note.Display);
            }

            if (isMedication)
            {
                medication.Add(note.Display);
            }

            if (isOpen)
            {
                open.Add(note.Display);
            }

            var isUnclassified = !isChange && !isMedication && !isOpen;
            if (isAbnormal || isUnclassified || isLatest)
            {
                status.Add(note.Display);
            }
        }

        var summary = new HandoverSummary(status, changes, medication, open);
        return Task.FromResult(summary);
    }

    private static Regex WordStart(params string[] patterns) =>
        new(@"\b(" + string.Join("|", patterns) + ")", RegexOptions.IgnoreCase | RegexOptions.Compiled);
}

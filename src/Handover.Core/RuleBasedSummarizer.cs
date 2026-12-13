namespace Handover.Core;

/// <summary>
/// Offline baseline. Keyword rules decide the sections. A note can appear in
/// more than one section. Any note with a threshold-flagged value or an alarm word
/// also goes to Status. Discussions and decisions go to Changes. Independently,
/// every numeric source note is copied into the protected source-values block.
/// </summary>
public sealed partial class RuleBasedSummarizer : IHandoverSummarizer
{
    public string Name => "rule-based";

    public Task<HandoverSummary> SummarizeAsync(IReadOnlyList<ShiftNote> notes, CancellationToken cancellationToken = default)
    {
        var terms = ClinicalTerms.Default;
        var rules = terms.SummaryRules;

        var status = new List<string>();
        var changes = new List<string>();
        var medication = new List<string>();
        var open = new List<string>();

        for (var i = 0; i < notes.Count; i++)
        {
            var note = notes[i];
            var text = note.Text;
            var isLatest = i == notes.Count - 1;

            var isChange = rules.ChangeTerms.IsMatch(text) || terms.DiscussionTerms.IsMatch(text);
            var isMedication = rules.MedicationTerms.IsMatch(text) || terms.MedicationEvent.IsMatch(text);
            var isOpen = rules.OpenActionPatterns.IsMatch(text) || terms.PendingTerms.IsMatch(text);
            var isAbnormal = ValueExtractor.Extract([note]).Any(r => r.Flag != ValueFlag.Normal)
                || rules.AbnormalTerms.IsMatch(text)
                || terms.AlarmTerms.IsMatch(text);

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
        return Task.FromResult(SourceValuePreserver.Attach(summary, notes));
    }

}

using System.Globalization;
using System.Text.RegularExpressions;

namespace Handover.Core;

public enum VerificationIssueKind
{
    ChangedSourceValues,
    DroppedAbnormalReading,
    DroppedAlarm,
    DroppedMedicationEvent,
    DroppedOpenAction,
    DroppedDiscussion,
    InventedNumber,
}

public sealed record VerificationIssue(VerificationIssueKind Kind, string Detail);

public sealed record VerificationResult(IReadOnlyList<VerificationIssue> Issues)
{
    public bool Passed => Issues.Count == 0;
}

/// <summary>
/// Checks that the protected source-values block exactly matches every original
/// note containing digits. No clinical threshold decides what is preserved.
/// AI narrative is also checked for required section timestamps and invented numbers.
/// Clinical meaning is not verified; lexicons come from config/clinical-terms.json.
/// </summary>
public static class HandoverVerifier
{
    private const string TimestampFormat = "yyyy-MM-dd HH:mm";

    private static readonly Regex StampPattern = new(@"^\d{4}-\d{2}-\d{2} \d{2}:\d{2}", RegexOptions.Compiled);

    // The lookbehind keeps digits inside words, such as the 2 in "SpO2" or "x2", from being read as numbers.
    private static readonly Regex Number = new(@"(?<![A-Za-z0-9])\d+(?:\.\d+)?", RegexOptions.Compiled);

    public static VerificationResult Verify(HandoverSummary summary, IReadOnlyList<ShiftNote> notes)
    {
        var issues = new List<VerificationIssue>();
        var sourceValues = SourceValuePreserver.Extract(notes);
        if (!summary.SourceValues.SequenceEqual(sourceValues, StringComparer.Ordinal))
            issues.Add(new VerificationIssue(VerificationIssueKind.ChangedSourceValues,
                "Source values must contain every original numeric note unchanged, in source order."));

        var status = summary.Status;
        var medication = summary.MedicationGiven;
        var openActions = summary.OpenActions;
        var statusStamps = StampsIn(status);
        var medicationStamps = StampsIn(medication);
        var openStamps = StampsIn(openActions);
        var changesStamps = StampsIn(summary.Changes);
        var terms = ClinicalTerms.Default;

        foreach (var reading in ValueExtractor.Extract(notes).Where(r => r.Flag != ValueFlag.Normal))
        {
            var stamp = reading.Timestamp.ToString(TimestampFormat, CultureInfo.InvariantCulture);
            if (!statusStamps.Contains(stamp))
            {
                issues.Add(new VerificationIssue(
                    VerificationIssueKind.DroppedAbnormalReading,
                    MissingDetail($"{stamp} '{reading.Raw}' ({reading.Flag})", stamp, "Status", status)));
            }
        }

        foreach (var note in notes.Where(n => terms.AlarmTerms.IsMatch(n.Text)))
        {
            var stamp = note.Timestamp.ToString(TimestampFormat, CultureInfo.InvariantCulture);
            if (!statusStamps.Contains(stamp))
            {
                issues.Add(new VerificationIssue(
                    VerificationIssueKind.DroppedAlarm,
                    MissingDetail($"{stamp} '{note.Text}'", stamp, "Status", status)));
            }
        }

        foreach (var note in notes.Where(n => terms.MedicationEvent.IsMatch(n.Text)))
        {
            var stamp = note.Timestamp.ToString(TimestampFormat, CultureInfo.InvariantCulture);
            if (!medicationStamps.Contains(stamp))
            {
                issues.Add(new VerificationIssue(
                    VerificationIssueKind.DroppedMedicationEvent,
                    MissingDetail($"{stamp} '{note.Text}'", stamp, "Medication given", medication)));
            }
        }

        foreach (var note in notes.Where(n => terms.PendingTerms.IsMatch(n.Text)))
        {
            var stamp = note.Timestamp.ToString(TimestampFormat, CultureInfo.InvariantCulture);
            if (!openStamps.Contains(stamp))
            {
                issues.Add(new VerificationIssue(
                    VerificationIssueKind.DroppedOpenAction,
                    MissingDetail($"{stamp} '{note.Text}'", stamp, "Open actions", openActions)));
            }
        }

        // Discussions, escalations and decisions are required in Changes. The lexicon is generic,
        // so it does not read expected.json.
        foreach (var note in notes.Where(n => terms.DiscussionTerms.IsMatch(n.Text)))
        {
            var stamp = note.Timestamp.ToString(TimestampFormat, CultureInfo.InvariantCulture);
            if (!changesStamps.Contains(stamp))
            {
                issues.Add(new VerificationIssue(
                    VerificationIssueKind.DroppedDiscussion,
                    MissingDetail($"{stamp} '{note.Text}'", stamp, "Changes", summary.Changes)));
            }
        }

        // Numbers in the note timestamps count as source numbers, so a bare date such as 2026-12-13
        // is not reported as invented. A missing time is still caught by the stamp checks above.
        var sourceNumbers = notes
            .SelectMany(n => NumbersIn(n.Text + " " + n.Timestamp.ToString(TimestampFormat, CultureInfo.InvariantCulture)))
            .ToHashSet();
        foreach (var line in AllLines(summary))
        {
            foreach (var number in NumbersIn(StripStamp(line)))
            {
                if (!sourceNumbers.Contains(number))
                {
                    issues.Add(new VerificationIssue(
                        VerificationIssueKind.InventedNumber,
                        $"Number {number} in '{line}' does not appear in any source note"));
                }
            }
        }

        return new VerificationResult(issues);
    }

    // Says when the note's date appears in the section without its time, so the retry knows what to fix.
    private static string MissingDetail(string subject, string stamp, string section, IEnumerable<string> lines)
    {
        var date = stamp[..10];
        var dateOnly = lines.Any(l => l.Contains(date, StringComparison.Ordinal) && !l.Contains(stamp, StringComparison.Ordinal));
        var hint = dateOnly ? $" (the date {date} is there but the time {stamp[11..]} is missing)" : string.Empty;
        return $"{subject} is missing from {section}{hint}";
    }

    private static HashSet<string> StampsIn(IEnumerable<string> lines) =>
        lines.Select(StampOf).Where(s => s is not null).Select(s => s!).ToHashSet();

    private static string? StampOf(string line)
    {
        var match = StampPattern.Match(line);
        return match.Success ? match.Value : null;
    }

    private static string StripStamp(string line) => StampPattern.Replace(line, string.Empty, 1);

    private static IEnumerable<double> NumbersIn(string text) =>
        Number.Matches(text).Select(m => double.Parse(m.Value, CultureInfo.InvariantCulture));

    private static IEnumerable<string> AllLines(HandoverSummary summary) =>
        summary.Status.Concat(summary.Changes).Concat(summary.MedicationGiven).Concat(summary.OpenActions);
}

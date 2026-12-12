using System.Globalization;
using System.Text.RegularExpressions;

namespace Handover.Core;

public enum ValueFlag
{
    Normal,
    Low,
    High,
}

public sealed record Reading(DateTime Timestamp, string Analyte, string Raw, double Value, ValueFlag Flag);

/// <summary>
/// Pulls labelled numeric readings out of free-text notes and flags them against
/// thresholds loaded from config/clinical-terms.json. The thresholds are illustrative
/// limits for this case study, not clinical guidance. Replace them with local ward
/// limits before any real use.
/// </summary>
public static class ValueExtractor
{
    public static IReadOnlyList<Reading> Extract(IEnumerable<ShiftNote> notes)
    {
        var readings = new List<Reading>();
        foreach (var note in notes)
        {
            foreach (var analyte in ClinicalTerms.Default.Thresholds)
            {
                foreach (Match match in analyte.Pattern.Matches(note.Text))
                {
                    var value = double.Parse(match.Groups["v"].Value, CultureInfo.InvariantCulture);
                    readings.Add(new Reading(note.Timestamp, analyte.Analyte, match.Value, value, Classify(value, analyte)));
                }
            }
        }

        return readings;
    }

    private static ValueFlag Classify(double value, ThresholdRule analyte)
    {
        if (analyte.Low is { } low && value < low)
        {
            return ValueFlag.Low;
        }

        if (analyte.High is { } high && value > high)
        {
            return ValueFlag.High;
        }

        return ValueFlag.Normal;
    }
}

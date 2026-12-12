using System.Globalization;
using System.Text.RegularExpressions;

namespace Handover.Core;

public sealed record ShiftNote(DateTime Timestamp, string Text)
{
    public string Display => $"{Timestamp:yyyy-MM-dd HH:mm} {Text}";
}

public static partial class ShiftNoteParser
{
    private const string TimestampFormat = "yyyy-MM-dd HH:mm";

    [GeneratedRegex(@"^(\d{4}-\d{2}-\d{2} \d{2}:\d{2}) (.+)$")]
    private static partial Regex LinePattern();

    public static IReadOnlyList<ShiftNote> Parse(IEnumerable<string> lines)
    {
        var notes = new List<ShiftNote>();
        foreach (var raw in lines)
        {
            var line = raw.Trim();
            if (line.Length == 0)
            {
                continue;
            }

            var match = LinePattern().Match(line);
            if (!match.Success)
            {
                throw new FormatException($"Note line must start with '{TimestampFormat}': {line}");
            }

            var timestamp = DateTime.ParseExact(match.Groups[1].Value, TimestampFormat, CultureInfo.InvariantCulture);
            notes.Add(new ShiftNote(timestamp, match.Groups[2].Value));
        }

        return notes.OrderBy(n => n.Timestamp).ToList();
    }
}

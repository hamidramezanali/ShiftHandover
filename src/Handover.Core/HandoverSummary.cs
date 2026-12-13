using System.Text;

namespace Handover.Core;

public sealed record HandoverSummary(
    IReadOnlyList<string> Status,
    IReadOnlyList<string> Changes,
    IReadOnlyList<string> MedicationGiven,
    IReadOnlyList<string> OpenActions)
{
    // Assigned by application code from original notes, never deserialized from AI.
    public IReadOnlyList<string> SourceValues { get; init; } = [];

    public string Render()
    {
        var builder = new StringBuilder();
        AppendSection(builder, "Status", Status);
        AppendSection(builder, "Changes", Changes);
        AppendSection(builder, "Medication given", MedicationGiven);
        AppendSection(builder, "Open actions", OpenActions);
        if (SourceValues.Count > 0)
            AppendSection(builder, "Source values — preserved", SourceValues);
        return builder.ToString();
    }

    private static void AppendSection(StringBuilder builder, string heading, IReadOnlyList<string> items)
    {
        builder.AppendLine($"## {heading}");
        if (items.Count == 0)
        {
            builder.AppendLine("- None documented.");
        }

        foreach (var item in items)
        {
            builder.AppendLine($"- {item}");
        }

        builder.AppendLine();
    }
}

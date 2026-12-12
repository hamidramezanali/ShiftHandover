using System.Text;

namespace Handover.Core;

public sealed record HandoverSummary(
    IReadOnlyList<string> Status,
    IReadOnlyList<string> Changes,
    IReadOnlyList<string> MedicationGiven,
    IReadOnlyList<string> OpenActions)
{
    public string Render()
    {
        var builder = new StringBuilder();
        AppendSection(builder, "Status", Status);
        AppendSection(builder, "Changes", Changes);
        AppendSection(builder, "Medication given", MedicationGiven);
        AppendSection(builder, "Open actions", OpenActions);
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

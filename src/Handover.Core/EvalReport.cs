using System.Text;

namespace Handover.Core;

public static class EvalReport
{
    public static string ToMarkdown(string summarizerName, string mode, DateTime runDate, IReadOnlyList<CaseResult> results)
    {
        var passed = results.Count(r => r.Passed);
        var builder = new StringBuilder();

        builder.AppendLine($"# Eval report: {summarizerName}");
        builder.AppendLine();
        builder.AppendLine($"- Run date: {runDate:yyyy-MM-dd HH:mm}");
        builder.AppendLine($"- Mode: {mode}");
        builder.AppendLine("- Checks are mechanical (section headings, flagged values kept in Status, required and forbidden text). They are not a clinical review.");
        builder.AppendLine($"- Result: {passed} of {results.Count} cases passed all checks");
        builder.AppendLine();

        builder.AppendLine("| Case | Complexity | Control | Result | Failed checks |");
        builder.AppendLine("| --- | --- | --- | --- | --- |");
        foreach (var result in results)
        {
            var failed = result.Checks.Where(c => !c.Passed).Select(c => c.Name).ToList();
            var outcome = result.Passed ? "Pass" : "Fail";
            var failedText = failed.Count == 0 ? "-" : string.Join("; ", failed);
            builder.AppendLine($"| {result.Case.Contract.Id} | {result.Case.Contract.Complexity} | {(result.Case.Contract.IsControl ? "yes" : "no")} | {outcome} | {failedText} |");
        }

        builder.AppendLine();
        builder.AppendLine("## Outputs");
        builder.AppendLine();
        foreach (var result in results)
        {
            builder.AppendLine($"### {result.Case.Contract.Id}");
            builder.AppendLine();
            builder.AppendLine("```text");
            builder.Append(result.Rendered);
            builder.AppendLine("```");
            builder.AppendLine();
        }

        return builder.ToString();
    }
}

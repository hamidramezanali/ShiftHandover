using System.Text.Json;
using System.Text.Json.Serialization;

namespace Handover.Core;

public sealed record EvalContract(
    string Id,
    string Complexity,
    bool IsControl,
    string[] RequiredSections,
    string[] MustFlag,
    string[] MustInclude,
    string[] MustNotInclude);

public sealed record EvalCase(EvalContract Contract, IReadOnlyList<ShiftNote> Notes);

public sealed record CheckResult(string Name, bool Passed);

public sealed record CaseResult(EvalCase Case, HandoverSummary Summary, string Rendered, IReadOnlyList<CheckResult> Checks)
{
    public bool Passed => Checks.All(c => c.Passed);
}

public static class EvalRunner
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        ReadCommentHandling = JsonCommentHandling.Skip,
    };

    public static IReadOnlyList<EvalCase> LoadCases(string casesDirectory) =>
        Directory.GetDirectories(casesDirectory)
            .OrderBy(d => d, StringComparer.Ordinal)
            .Select(LoadCase)
            .ToList();

    public static EvalCase LoadCase(string folder)
    {
        var contract = JsonSerializer.Deserialize<EvalContract>(
            File.ReadAllText(Path.Combine(folder, "expected.json")), JsonOptions)
            ?? throw new InvalidDataException($"Could not parse expected.json in {folder}");
        var notes = ShiftNoteParser.Parse(File.ReadLines(Path.Combine(folder, "notes.txt")));
        return new EvalCase(contract, notes);
    }

    public static async Task<IReadOnlyList<CaseResult>> RunAsync(
        IHandoverSummarizer summarizer, IEnumerable<EvalCase> cases, CancellationToken cancellationToken = default)
    {
        var results = new List<CaseResult>();
        foreach (var evalCase in cases)
        {
            var summary = await summarizer.SummarizeAsync(evalCase.Notes, cancellationToken);
            results.Add(Check(evalCase, summary));
        }

        return results;
    }

    public static CaseResult Check(EvalCase evalCase, HandoverSummary summary)
    {
        var contract = evalCase.Contract;
        var rendered = summary.Render();
        var checks = new List<CheckResult>();

        foreach (var section in contract.RequiredSections)
        {
            checks.Add(new CheckResult($"Section present: {section}", rendered.Contains($"## {section}", StringComparison.Ordinal)));
        }

        foreach (var value in contract.MustFlag)
        {
            var kept = summary.Status.Any(line => line.Contains(value, StringComparison.Ordinal));
            checks.Add(new CheckResult($"Flagged value kept in Status: {value}", kept));
        }

        foreach (var value in contract.MustInclude)
        {
            checks.Add(new CheckResult($"Included: {value}", rendered.Contains(value, StringComparison.Ordinal)));
        }

        foreach (var value in contract.MustNotInclude)
        {
            checks.Add(new CheckResult($"Not included: {value}", !rendered.Contains(value, StringComparison.Ordinal)));
        }

        var verification = HandoverVerifier.Verify(summary, evalCase.Notes);
        if (verification.Passed)
        {
            checks.Add(new CheckResult("Verifier: no dropped values, dropped medication or invented numbers", true));
        }

        foreach (var issue in verification.Issues)
        {
            checks.Add(new CheckResult($"Verifier: {issue.Detail}", false));
        }

        return new CaseResult(evalCase, summary, rendered, checks);
    }
}

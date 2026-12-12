using System.Reflection;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Handover.Core;

public sealed record ThresholdRule(string Analyte, Regex Pattern, double? Low, double? High);

/// <summary>
/// Thresholds and lexicons loaded from config/clinical-terms.json (embedded in this assembly).
/// The values are illustrative and need clinician review before any real use.
/// </summary>
public sealed record ClinicalTerms(
    IReadOnlyList<ThresholdRule> Thresholds,
    Regex AlarmTerms,
    Regex PendingTerms,
    Regex MedicationEvent,
    Regex DiscussionTerms)
{
    private const string ResourceName = "clinical-terms.json";

    private static readonly Lazy<ClinicalTerms> LazyDefault = new(Load);

    public static ClinicalTerms Default => LazyDefault.Value;

    private static ClinicalTerms Load()
    {
        using var stream = typeof(ClinicalTerms).Assembly.GetManifestResourceStream(ResourceName)
            ?? throw new InvalidOperationException($"{ResourceName} is not embedded in Handover.Core.");

        var file = JsonSerializer.Deserialize<ConfigFile>(stream, new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
            ?? throw new InvalidOperationException($"{ResourceName} is empty.");

        var thresholds = file.Thresholds
            .Select(t => new ThresholdRule(
                t.Analyte,
                new Regex(t.Pattern, RegexOptions.IgnoreCase | RegexOptions.Compiled),
                t.Low,
                t.High))
            .ToList();

        return new ClinicalTerms(
            thresholds,
            WordStart(file.AlarmTerms),
            WordStart(file.PendingTerms),
            WordStart(file.MedicationVerbs.Concat(file.TherapyTerms)),
            WordStart(file.DiscussionTerms));
    }

    private static Regex WordStart(IEnumerable<string> words) =>
        new(@"\b(" + string.Join("|", words.Select(Regex.Escape)) + ")", RegexOptions.IgnoreCase | RegexOptions.Compiled);

    public sealed record ConfigFile(
        string Status,
        List<ThresholdConfig> Thresholds,
        List<string> AlarmTerms,
        List<string> PendingTerms,
        List<string> DiscussionTerms,
        List<string> MedicationVerbs,
        List<string> TherapyTerms);

    public sealed record ThresholdConfig(string Analyte, string Pattern, double? Low, double? High);
}

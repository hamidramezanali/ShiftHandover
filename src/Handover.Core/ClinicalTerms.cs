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
    Regex DiscussionTerms,
    SummaryClassificationRules SummaryRules)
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
            WordStart(file.DiscussionTerms),
            new SummaryClassificationRules(
                WordStart(file.SummaryRules.AbnormalTerms),
                WordStart(file.SummaryRules.ChangeTerms),
                WordStart(file.SummaryRules.MedicationTerms),
                // Patterns support the negative lookahead that excludes "reviewed".
                new Regex(@"\b(" + string.Join("|", file.SummaryRules.OpenActionPatterns) + ")",
                    RegexOptions.IgnoreCase | RegexOptions.Compiled)));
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
        List<string> TherapyTerms,
        SummaryRuleConfig SummaryRules);

    public sealed record SummaryRuleConfig(
        List<string> AbnormalTerms,
        List<string> ChangeTerms,
        List<string> MedicationTerms,
        List<string> OpenActionPatterns);

    public sealed record ThresholdConfig(string Analyte, string Pattern, double? Low, double? High);
}

/// <summary>Keyword matches used only to classify the offline summary.</summary>
public sealed record SummaryClassificationRules(
    Regex AbnormalTerms,
    Regex ChangeTerms,
    Regex MedicationTerms,
    Regex OpenActionPatterns);

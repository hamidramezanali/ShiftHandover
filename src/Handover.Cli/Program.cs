using Handover.Core;
using Handover.Cli;

const string Usage = """
    Usage:
      dotnet run --project src\Handover.Cli -- summarize <case-folder> [--llm]
      dotnet run --project src\Handover.Cli -- eval
      dotnet run --project src\Handover.Cli -- eval --llm
    
    --llm uses LLM_PROVIDER (openai by default, or ollama). LLM_MODEL overrides the model.
    OpenAI needs OPENAI_API_KEY. Ollama defaults to localhost:11434/v1/ and qwen3:8b.
    A draft that fails the verifier gets one retry with the verifier's complaints.
    If it still fails, or there is no key, the rule-based summary is used and the reason is printed.
    eval --llm runs every case three times through the gate and writes docs\evals\eval-llm-gated-<date>.md.
    """;

if (args is ["summarize", var caseFolder])
{
    return await SummarizeAsync(caseFolder, useLlm: false);
}

if (args is ["summarize", var llmFolder, "--llm"])
{
    return await SummarizeAsync(llmFolder, useLlm: true);
}

if (args is ["eval"])
{
    return await EvalAsync();
}

if (args is ["eval", "--llm"])
{
    return await EvalLlmAsync();
}

Console.WriteLine(Usage);
return 0;

static async Task<int> SummarizeAsync(string caseFolder, bool useLlm)
{
    var folder = Path.GetFullPath(caseFolder);
    var notesPath = Path.Combine(folder, "notes.txt");
    if (!File.Exists(notesPath))
    {
        Console.Error.WriteLine($"No notes.txt found in {folder}");
        return 1;
    }

    var notes = ShiftNoteParser.Parse(File.ReadLines(notesPath));
    var fallback = new RuleBasedSummarizer();

    if (!useLlm)
    {
        Console.Write((await fallback.SummarizeAsync(notes)).Render());
        return 0;
    }

    var root = FindRepoRoot();
    var prompt = await File.ReadAllTextAsync(Path.Combine(root, "prompts", "handover.v1.md"));
    using var providers = new LlmProviderFactory();
    var primary = CreateLlmSummarizer(prompt, providers);
    var outcome = await new GatedSummarizer(primary, fallback).SummarizeAsync(notes);

    Console.Error.WriteLine($"Source: {outcome.Source} (attempts: {outcome.Attempts})");
    if (outcome.FallbackReason is not null)
    {
        Console.Error.WriteLine($"Fallback reason: {outcome.FallbackReason}");
    }

    Console.Write(outcome.Summary.Render());
    return 0;
}

static IHandoverSummarizer CreateLlmSummarizer(string prompt, LlmProviderFactory providers)
{
    var settings = LlmSettings.FromEnvironment();
    try
    {
        var client = providers.CreateClient(settings);
        return new LlmSummarizer(client, prompt, $"llm:{settings.Provider}/{settings.Model}");
    }
    catch (InvalidOperationException ex)
    {
        return new UnavailableSummarizer(ex.Message);
    }
}

static async Task<int> EvalAsync()
{
    var root = FindRepoRoot();
    var cases = EvalRunner.LoadCases(Path.Combine(root, "data", "cases"));
    var summarizer = new RuleBasedSummarizer();
    var results = await EvalRunner.RunAsync(summarizer, cases);

    var evalsDirectory = Path.Combine(root, "docs", "evals");
    Directory.CreateDirectory(evalsDirectory);
    var runDate = DateTime.Now;
    var reportPath = Path.Combine(evalsDirectory, $"eval-{summarizer.Name}-{runDate:yyyy-MM-dd}.md");
    await File.WriteAllTextAsync(reportPath, EvalReport.ToMarkdown(summarizer.Name, "offline, deterministic", runDate, results));

    var passed = results.Count(r => r.Passed);
    Console.WriteLine($"{summarizer.Name}: {passed} of {results.Count} cases passed all checks.");
    Console.WriteLine($"Report: {reportPath}");
    return 0;
}

static async Task<int> EvalLlmAsync()
{
    const int runsPerCase = 3;
    var root = FindRepoRoot();
    var cases = EvalRunner.LoadCases(Path.Combine(root, "data", "cases"));
    var prompt = await File.ReadAllTextAsync(Path.Combine(root, "prompts", "handover.v1.md"));
    using var providers = new LlmProviderFactory();
    var primary = CreateLlmSummarizer(prompt, providers);
    if (primary is UnavailableSummarizer unavailable)
    {
        Console.Error.WriteLine(unavailable.Reason);
        return 1;
    }

    var gate = new GatedSummarizer(primary, new RuleBasedSummarizer());

    var results = new List<CaseResult>();
    var gateLog = new List<string>();
    var fallbacks = 0;
    foreach (var evalCase in cases)
    {
        for (var run = 1; run <= runsPerCase; run++)
        {
            var outcome = await gate.SummarizeAsync(evalCase.Notes);
            var result = EvalRunner.Check(evalCase, outcome.Summary);
            results.Add(result);
            if (outcome.FallbackReason is not null)
            {
                fallbacks++;
            }

            var checks = result.Passed
                ? "all passed"
                : string.Join(", ", result.Checks.Where(c => !c.Passed).Select(c => c.Name));
            var reason = (outcome.FallbackReason ?? "-").Replace("|", "/");
            gateLog.Add($"| {evalCase.Contract.Id} | {run} | {outcome.Source} | {outcome.Attempts} | {reason} | {checks.Replace("|", "/")} |");
        }
    }

    var evalsDirectory = Path.Combine(root, "docs", "evals");
    Directory.CreateDirectory(evalsDirectory);
    var runDate = DateTime.Now;
    var reportPath = Path.Combine(evalsDirectory, $"eval-llm-gated-{runDate:yyyy-MM-dd}.md");
    var report = EvalReport.ToMarkdown("llm-gated", $"live, gated, {primary.Name}, 3 runs per case", runDate, results)
        + Environment.NewLine
        + "## Gate log" + Environment.NewLine + Environment.NewLine
        + "| Case | Run | Source | Attempts | Fallback reason | Checks |" + Environment.NewLine
        + "|---|---|---|---|---|---|" + Environment.NewLine
        + string.Join(Environment.NewLine, gateLog) + Environment.NewLine;
    await File.WriteAllTextAsync(reportPath, report);

    var passed = results.Count(r => r.Passed);
    Console.WriteLine($"llm-gated: {passed} of {results.Count} runs passed all checks. Fallback used in {fallbacks} runs.");
    Console.WriteLine($"Report: {reportPath}");
    return 0;
}

static string FindRepoRoot()
{
    var directory = new DirectoryInfo(Directory.GetCurrentDirectory());
    while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "Handover.sln")))
    {
        directory = directory.Parent;
    }

    return directory?.FullName ?? throw new InvalidOperationException("Run from inside the shift-handover repository (Handover.sln not found).");
}

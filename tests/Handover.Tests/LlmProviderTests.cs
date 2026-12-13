using Handover.Cli;
using Handover.Core;
using Microsoft.Extensions.AI;

namespace Handover.Tests;

public class LlmProviderTests
{
    private static LlmSettings Settings(params (string Name, string Value)[] values)
    {
        var environment = values.ToDictionary(v => v.Name, v => v.Value);
        return LlmSettings.FromEnvironment(name => environment.GetValueOrDefault(name));
    }

    [Fact]
    public void ExistingOpenAiConfigurationStillWorks()
    {
        var settings = Settings(("OPENAI_MODEL", "existing-model"), ("OPENAI_API_KEY", "synthetic-key"));
        Assert.Equal("openai", settings.Provider);
        Assert.Equal("existing-model", settings.Model);
        using var factory = new LlmProviderFactory();
        Assert.NotNull(factory.CreateClient(settings)); // Construction only; no API request.
    }

    [Fact]
    public void OllamaDoesNotRequireAnOpenAiKey()
    {
        var settings = Settings(("LLM_PROVIDER", " OLLAMA "), ("OLLAMA_MODEL", "installed-qwen"));
        Assert.Equal("ollama", settings.Provider);
        Assert.Equal("installed-qwen", settings.Model);
        Assert.Equal("http://localhost:11434/v1/", settings.Endpoint);
        Assert.Null(settings.ApiKey);
        using var factory = new LlmProviderFactory();
        Assert.NotNull(factory.CreateClient(settings)); // Construction only; no server needed.
    }

    [Fact]
    public void GenericOverridesTakePrecedence()
    {
        var settings = Settings(("LLM_PROVIDER", "ollama"), ("OLLAMA_MODEL", "old-model"),
            ("LLM_MODEL", "selected-model"), ("LLM_ENDPOINT", "http://localhost:1234/v1/"));
        Assert.Equal("selected-model", settings.Model);
        Assert.Equal("http://localhost:1234/v1/", settings.Endpoint);
    }

    [Fact]
    public void MissingOpenAiKeyIsReportedBeforeAnyRequest()
    {
        using var factory = new LlmProviderFactory();
        var error = Assert.Throws<InvalidOperationException>(() => factory.CreateClient(Settings()));
        Assert.Contains("OPENAI_API_KEY", error.Message);
    }

    [Fact]
    public void UnknownProviderDoesNotSilentlyUseOpenAi()
    {
        using var factory = new LlmProviderFactory();
        Assert.Throws<InvalidOperationException>(() => factory.CreateClient(Settings(("LLM_PROVIDER", "typo"))));
    }

    [Theory]
    [InlineData("not-a-url")]
    [InlineData("file:///tmp/llm")]
    [InlineData("https://user:password@example.com/v1/")]
    public void InvalidEndpointIsRejectedWithoutEchoingItsContents(string endpoint)
    {
        using var factory = new LlmProviderFactory();
        var settings = Settings(("LLM_PROVIDER", "ollama"), ("LLM_ENDPOINT", endpoint));
        var error = Assert.Throws<InvalidOperationException>(() => factory.CreateClient(settings));
        Assert.DoesNotContain(endpoint, error.Message);
    }

    [Fact]
    public void OllamaWithoutEndpointCannotAccidentallyUseTheCloudDefault()
    {
        using var factory = new LlmProviderFactory();
        Assert.Throws<InvalidOperationException>(() => factory.CreateClient(new LlmSettings { Provider = "ollama" }));
    }

    [Fact]
    public async Task AnotherProviderUsesTheSameSummarizerAndGate()
    {
        // Mock only: demonstrates extension without modifying LlmSummarizer or the verifier.
        using var factory = new LlmProviderFactory();
        factory.Register("future-provider", _ => new MockChatClient(() =>
            """{"status":["2026-12-11 08:00 Resting comfortably."],"changes":[],"medication_given":[],"open_actions":[]}"""));
        var settings = new LlmSettings { Provider = "FUTURE-PROVIDER", Model = "test-model" };
        var primary = new LlmSummarizer(factory.CreateClient(settings), "test prompt", "llm:future-provider/test-model");
        var gate = new GatedSummarizer(primary, new RuleBasedSummarizer());
        var outcome = await gate.SummarizeAsync([new ShiftNote(new DateTime(2026, 12, 11, 8, 0, 0), "Resting comfortably.")]);
        Assert.Equal(primary.Name, outcome.Source);
        Assert.Equal(1, outcome.Attempts);
        Assert.Null(outcome.FallbackReason);
    }
}

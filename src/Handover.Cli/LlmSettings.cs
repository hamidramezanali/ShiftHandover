namespace Handover.Cli;

/// <summary>Reads configuration only. Does not connect to a provider.</summary>
public sealed class LlmSettings
{
    public string Provider { get; init; } = "openai";
    public string Model { get; init; } = "gpt-4o-mini";
    public string? ApiKey { get; init; }
    public string? Endpoint { get; init; }

    public static LlmSettings FromEnvironment(Func<string, string?>? read = null)
    {
        read ??= Environment.GetEnvironmentVariable;
        string? Value(string name)
        {
            var value = read(name);
            return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }
        var provider = (Value("LLM_PROVIDER") ?? "openai").ToLowerInvariant();
        return new LlmSettings
        {
            Provider = provider,
            Model = Value("LLM_MODEL") ?? (provider == "ollama"
                ? Value("OLLAMA_MODEL") ?? "qwen3:8b"
                : Value("OPENAI_MODEL") ?? "gpt-4o-mini"),
            ApiKey = Value("OPENAI_API_KEY"),
            Endpoint = Value("LLM_ENDPOINT") ?? (provider == "ollama"
                ? Value("OLLAMA_ENDPOINT") ?? "http://localhost:11434/v1/"
                : null),
        };
    }
}

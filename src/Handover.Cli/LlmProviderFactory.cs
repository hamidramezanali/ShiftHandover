using System.ClientModel;
using Microsoft.Extensions.AI;
using OpenAI;

namespace Handover.Cli;

/// <summary>Provider-specific wiring. Register another IChatClient adapter here.</summary>
public sealed class LlmProviderFactory : IDisposable
{
    private readonly Dictionary<string, Func<LlmSettings, IChatClient>> providers = new(StringComparer.OrdinalIgnoreCase);
    private readonly List<IChatClient> clients = [];

    public LlmProviderFactory()
    {
        Register("openai", settings =>
        {
            if (string.IsNullOrWhiteSpace(settings.ApiKey))
                throw new InvalidOperationException("OPENAI_API_KEY is not set.");
            return OpenAiCompatible(settings, settings.ApiKey);
        });
        // Local Ollama ignores this placeholder key; never forward the OpenAI key.
        Register("ollama", settings =>
        {
            if (string.IsNullOrWhiteSpace(settings.Endpoint))
                throw new InvalidOperationException("Ollama requires a local server endpoint.");
            return OpenAiCompatible(settings, "ollama");
        });
    }

    public void Register(string name, Func<LlmSettings, IChatClient> createClient)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(createClient);
        providers.Add(name, createClient);
    }

    public IChatClient CreateClient(LlmSettings settings)
    {
        if (!providers.TryGetValue(settings.Provider, out var create))
            throw new InvalidOperationException($"Unknown LLM provider. Registered providers: {string.Join(", ", providers.Keys)}.");
        if (string.IsNullOrWhiteSpace(settings.Model))
            throw new InvalidOperationException("LLM model must not be empty.");
        var client = create(settings);
        clients.Add(client);
        return client;
    }

    private static IChatClient OpenAiCompatible(LlmSettings settings, string key)
    {
        var options = new OpenAIClientOptions();
        if (settings.Endpoint is not null)
        {
            if (!Uri.TryCreate(settings.Endpoint, UriKind.Absolute, out var endpoint)
                || (endpoint.Scheme != "http" && endpoint.Scheme != "https")
                || !string.IsNullOrEmpty(endpoint.UserInfo))
                throw new InvalidOperationException("LLM endpoint must be an absolute HTTP(S) URL without credentials.");
            options.Endpoint = endpoint;
        }
        return new OpenAIClient(new ApiKeyCredential(key), options)
            .GetChatClient(settings.Model).AsIChatClient();
    }

    public void Dispose()
    {
        foreach (var client in clients) client.Dispose();
        clients.Clear();
    }
}

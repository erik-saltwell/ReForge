using Microsoft.Extensions.AI;
using ReScribe.Core.Config;
using ReScribe.Core.Models;

namespace ReScribe.Core.Llm;

/// <include file="ChatClientFactory.rescribe.xml" path="doc/members/member[@id='94694533be454c17']/documentation/*" />
public sealed class ChatClientFactory
{
    private readonly IEnvironmentReader _environmentReader;
    private readonly ICredentialsStore _credentialsStore;
    private readonly HttpClient? _sharedHttpClient;

    /// <include file="ChatClientFactory.rescribe.xml" path="doc/members/member[@id='5a4359d6c86b4c51']/documentation/*" />
    public ChatClientFactory(
        IEnvironmentReader? environmentReader = null,
        HttpClient? sharedHttpClient = null,
        ICredentialsStore? credentialsStore = null)
    {
        _environmentReader = environmentReader ?? SystemEnvironmentReader.Instance;
        _sharedHttpClient = sharedHttpClient;
        _credentialsStore = credentialsStore ??
                            (ReferenceEquals(_environmentReader, SystemEnvironmentReader.Instance)
                                ? FileCredentialsStore.CreateDefault(env: _environmentReader)
                                : EmptyCredentialsStore.Instance);
    }

    /// <include file="ChatClientFactory.rescribe.xml" path="doc/members/member[@id='e31a20a8a20147c5']/documentation/*" />
    public IChatClient Create(ConfigResolver configResolver)
    {
        ArgumentNullException.ThrowIfNull(configResolver);

        // Enforce explicit provider/model/endpoint/API-key guard (RS9001).
        configResolver.ValidateLlmReadyForAnalysis();

        return Create(configResolver.ProjectConfig.Llm);
    }

    /// <include file="ChatClientFactory.rescribe.xml" path="doc/members/member[@id='38a8a61ba35a4428']/documentation/*" />
    public IChatClient Create(ResolvedLlmConfig llmConfig)
    {
        ArgumentNullException.ThrowIfNull(llmConfig);

        if (llmConfig.Provider.Value is not { } provider)
        {
            throw new ConfigurationException(
                "No LLM provider configured. Configure '[llm].provider' in rescribe.toml or pass '--provider NAME'.");
        }

        // Reject undefined provider values up front so they never reach credential lookup or provider-name formatting.
        if (!Enum.IsDefined(provider))
        {
            throw new ConfigurationException($"Unsupported LLM provider '{provider}'.");
        }

        if (string.IsNullOrWhiteSpace(llmConfig.Model.Value))
        {
            throw new ConfigurationException(
                "No LLM model configured. Configure '[llm].model' in rescribe.toml or pass '--model NAME'.");
        }

        var model = llmConfig.Model.Value;
        var timeout = TimeSpan.FromSeconds(llmConfig.TimeoutSeconds.Value);
        var apiKeyEnv = llmConfig.ApiKeyEnv.Value;
        var apiKey = !string.IsNullOrEmpty(apiKeyEnv)
            ? _environmentReader.GetEnvironmentVariable(apiKeyEnv)
            : null;

        if (string.IsNullOrWhiteSpace(apiKey))
        {
            apiKey = _credentialsStore.TryGetApiKey(provider);
        }

        var requiresKey = provider != LlmProviderKind.OpenAiCompatible ||
                          llmConfig.ApiKeyEnv.Origin.Layer != ConfigLayer.Default;

        if (requiresKey && string.IsNullOrWhiteSpace(apiKey))
        {
            var provName = ConfigParsingHelpers.FormatProvider(provider);
            throw new ConfigurationException(
                $"No API key found for provider '{provName}'. Run 'rescribe auth set {provName}' or set environment variable '{apiKeyEnv}'.");
        }

        return provider switch
        {
            LlmProviderKind.OpenAi or LlmProviderKind.AzureOpenAi or LlmProviderKind.OpenAiCompatible =>
                new OpenAiCompatibleChatClient(
                    provider,
                    model,
                    llmConfig.Endpoint.Value,
                    apiKey,
                    timeout,
                    _sharedHttpClient),

            LlmProviderKind.Anthropic =>
                new AnthropicChatClient(
                    model,
                    llmConfig.Endpoint.Value,
                    apiKey!,
                    timeout,
                    _sharedHttpClient),

            LlmProviderKind.Gemini =>
                new GeminiChatClient(
                    model,
                    llmConfig.Endpoint.Value,
                    apiKey!,
                    timeout,
                    _sharedHttpClient),

            _ => throw new ConfigurationException($"Unsupported LLM provider '{provider}'.")
        };
    }

    /// <include file="ChatClientFactory.rescribe.xml" path="doc/members/member[@id='2e157642cae84777']/documentation/*" />
    public static string BuildModelIdentity(ResolvedLlmConfig llmConfig)
    {
        var provider = llmConfig.Provider.Value is { } p
            ? ConfigParsingHelpers.FormatProvider(p)
            : "none";
        var model = llmConfig.Model.Value ?? "none";
        var endpoint = llmConfig.Endpoint.Value?.ToString() ?? string.Empty;
        return $"{provider}:{model}:{endpoint}";
    }
}

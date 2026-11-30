using System.Text.Json;
using PaymentReconciliation.Modules.Webhooks.Application;
using PaymentReconciliation.SharedKernel.Results;

namespace PaymentReconciliation.Modules.Webhooks.Infrastructure;

// The shape every provider has used so far: `id`, `type`, and a `data` object.
// Registered as the fallback so unknown providers keep working exactly as before.
public sealed class DefaultProviderAdapter : IProviderAdapter
{
    public const string FallbackKey = "*";

    public string Provider => FallbackKey;

    public ProviderPayloadShape Shape => ProviderPayloadShape.Default;

    public Result<(string EventId, string EventType)> ReadEnvelope(JsonElement root)
    {
        var eventId = ReadString(root, "id");
        var eventType = ReadString(root, "type");

        var failures = new Dictionary<string, string[]>();
        if (string.IsNullOrWhiteSpace(eventId))
        {
            failures["id"] = ["Provider event id is required."];
        }

        if (string.IsNullOrWhiteSpace(eventType))
        {
            failures["type"] = ["Event type is required."];
        }

        return failures.Count > 0
            ? Result.Failure<(string, string)>(
                Error.Validation("webhook.malformed", "Webhook payload is missing required fields.", failures))
            : Result.Success((eventId!, eventType!));
    }

    internal static string? ReadString(JsonElement element, string propertyName)
        => element.TryGetProperty(propertyName, out var property) && property.ValueKind == JsonValueKind.String
            ? property.GetString()
            : null;
}

public sealed class ProviderAdapterRegistry(IEnumerable<IProviderAdapter> adapters)
{
    private readonly Dictionary<string, IProviderAdapter> _adapters = adapters
        .Where(adapter => !string.Equals(adapter.Provider, DefaultProviderAdapter.FallbackKey, StringComparison.Ordinal))
        .GroupBy(adapter => adapter.Provider, StringComparer.OrdinalIgnoreCase)
        .ToDictionary(group => group.Key, group => group.First(), StringComparer.OrdinalIgnoreCase);

    private readonly IProviderAdapter _fallback = adapters
        .First(adapter => string.Equals(adapter.Provider, DefaultProviderAdapter.FallbackKey, StringComparison.Ordinal));

    public IProviderAdapter Resolve(string provider)
        => _adapters.TryGetValue(provider.Trim(), out var adapter) ? adapter : _fallback;

    public bool IsKnown(string provider) => _adapters.ContainsKey(provider.Trim());
}

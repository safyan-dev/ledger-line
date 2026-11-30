using System.Globalization;
using Microsoft.Extensions.Logging;
using System.Text.Json;
using PaymentReconciliation.Modules.Payments.Contracts;
using PaymentReconciliation.Modules.Webhooks.Application;
using PaymentReconciliation.SharedKernel.Results;

namespace PaymentReconciliation.Modules.Webhooks.Infrastructure;

public sealed class JsonWebhookPayloadParser(
    ProviderAdapterRegistry adapters,
    ILogger<JsonWebhookPayloadParser> logger) : IWebhookPayloadParser
{
    private static readonly HashSet<string> UnknownProvidersLogged = new(StringComparer.OrdinalIgnoreCase);

    public Result<ParsedWebhookEvent> Parse(string provider, string rawBody)
    {
        if (string.IsNullOrWhiteSpace(rawBody))
        {
            return Result.Failure<ParsedWebhookEvent>(
                Error.Validation("webhook.malformed", "Webhook payload is empty."));
        }

        JsonDocument document;
        try
        {
            document = JsonDocument.Parse(rawBody);
        }
        catch (JsonException)
        {
            return Result.Failure<ParsedWebhookEvent>(
                Error.Unprocessable("webhook.malformed", "Webhook payload is not valid JSON."));
        }

        using (document)
        {
            var root = document.RootElement;
            var adapter = adapters.Resolve(provider);

            if (!adapters.IsKnown(provider) && UnknownProvidersLogged.Add(provider))
            {
                logger.LogInformation(
                    "No adapter registered for provider {Provider}; using the default payload shape.",
                    provider);
            }

            var envelope = adapter.ReadEnvelope(root);
            if (envelope.IsFailure)
            {
                return Result.Failure<ParsedWebhookEvent>(envelope.Error!);
            }

            var (providerEventId, eventType) = envelope.Value;

            if (!string.Equals(eventType, "payment.succeeded", StringComparison.OrdinalIgnoreCase)
                && !string.Equals(eventType, "payment.failed", StringComparison.OrdinalIgnoreCase))
            {
                return Result.Success(new ParsedWebhookEvent(
                    providerEventId,
                    eventType,
                    Payment: null,
                    IgnoredReason: $"Event type '{eventType}' is not handled."));
            }

            if (!root.TryGetProperty("data", out var data) || data.ValueKind != JsonValueKind.Object)
            {
                return Result.Failure<ParsedWebhookEvent>(
                    Error.Validation("webhook.malformed", "Payment webhook is missing the data object."));
            }

            var shape = adapter.Shape;
            var failures = new Dictionary<string, string[]>();

            var providerPaymentId = ReadFirstString(data, shape.PaymentIdPaths);
            if (string.IsNullOrWhiteSpace(providerPaymentId))
            {
                failures["data.paymentId"] = ["Payment id is required."];
            }

            var reference = ReadFirstString(data, shape.ReferencePaths);
            var customerReference = ReadFirstString(data, shape.CustomerReferencePaths);

            var orderIdValue = ReadFirstString(data, shape.OrderIdPaths);
            Guid? orderId = null;

            if (!string.IsNullOrWhiteSpace(orderIdValue))
            {
                if (Guid.TryParse(orderIdValue, out var parsedOrderId))
                {
                    orderId = parsedOrderId;
                }
                else
                {
                    failures["data.orderId"] = ["Order id must be a valid GUID."];
                }
            }

            if (orderId is null
                && string.IsNullOrWhiteSpace(reference)
                && string.IsNullOrWhiteSpace(customerReference))
            {
                failures["data.orderId"] = ["Order id, reference or customer reference is required."];
            }

            var rawAmount = ReadFirstDecimal(data, shape.AmountPaths);
            if (rawAmount is null or <= 0)
            {
                failures["data.amount"] = ["Amount must be greater than zero."];
            }

            var currency = ReadFirstString(data, shape.CurrencyPaths);
            if (string.IsNullOrWhiteSpace(currency) || currency.Length != 3)
            {
                failures["data.currency"] = ["Currency must be a three-letter ISO code."];
            }

            if (failures.Count > 0)
            {
                return Result.Failure<ParsedWebhookEvent>(
                    Error.Validation("webhook.malformed", "Webhook payment data is invalid.", failures));
            }

            // The representation is declared by the adapter. Dividing a provider's
            // decimal majors by 100 recorded it at one hundredth of its value.
            var amount = shape.Amount == AmountRepresentation.MinorUnits
                ? decimal.Round(rawAmount!.Value / 100m, 2, MidpointRounding.AwayFromZero)
                : decimal.Round(rawAmount!.Value, 2, MidpointRounding.AwayFromZero);

            var receivedAt = ReadFirstDateTimeOffset(data, shape.ReceivedAtPaths)
                             ?? ReadFirstUnixTimestamp(root, shape.UnixTimestampPaths)
                             ?? DateTimeOffset.UtcNow;

            var payment = new ProviderPaymentData(
                provider,
                providerPaymentId!,
                orderId,
                amount,
                currency!.ToUpperInvariant(),
                ReadFirstString(data, shape.CustomerNamePaths),
                customerReference,
                reference,
                receivedAt,
                ReadFirstString(data, shape.FailureReasonPaths));

            return Result.Success(new ParsedWebhookEvent(providerEventId, eventType, payment, IgnoredReason: null));
        }
    }

    private static string? ReadFirstString(JsonElement element, IReadOnlyList<string> paths)
    {
        foreach (var path in paths)
        {
            if (element.TryGetProperty(path, out var property) && property.ValueKind == JsonValueKind.String)
            {
                return property.GetString();
            }
        }

        return null;
    }

    private static decimal? ReadFirstDecimal(JsonElement element, IReadOnlyList<string> paths)
    {
        foreach (var path in paths)
        {
            if (!element.TryGetProperty(path, out var property))
            {
                continue;
            }

            var value = property.ValueKind switch
            {
                JsonValueKind.Number when property.TryGetDecimal(out var number) => number,
                JsonValueKind.String when decimal.TryParse(
                    property.GetString(), NumberStyles.Number, CultureInfo.InvariantCulture, out var parsed) => parsed,
                _ => (decimal?)null
            };

            if (value is not null)
            {
                return value;
            }
        }

        return null;
    }

    private static DateTimeOffset? ReadFirstDateTimeOffset(JsonElement element, IReadOnlyList<string> paths)
    {
        foreach (var path in paths)
        {
            if (element.TryGetProperty(path, out var property)
                && property.ValueKind == JsonValueKind.String
                && DateTimeOffset.TryParse(
                    property.GetString(),
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.AssumeUniversal,
                    out var value))
            {
                return value;
            }
        }

        return null;
    }

    private static DateTimeOffset? ReadFirstUnixTimestamp(JsonElement element, IReadOnlyList<string> paths)
    {
        foreach (var path in paths)
        {
            if (element.TryGetProperty(path, out var property) && property.ValueKind == JsonValueKind.Number)
            {
                return DateTimeOffset.FromUnixTimeSeconds(property.GetInt64());
            }
        }

        return null;
    }
}

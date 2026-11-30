using System.Text.Json;
using PaymentReconciliation.SharedKernel.Results;

namespace PaymentReconciliation.Modules.Webhooks.Application;

public enum AmountRepresentation
{
    // 2000 means 20.00. Most providers (Stripe, Adyen) send this.
    MinorUnits,

    // 20.00 means 20.00. Some send decimal majors directly.
    MajorUnits
}

// Declares how one provider's payload maps onto our canonical shape. The point is
// that the amount representation and timestamp handling are stated per provider
// instead of assumed globally: a provider sending decimal majors was previously
// divided by 100 and silently recorded at one hundredth of its value.
public sealed record ProviderPayloadShape(
    AmountRepresentation Amount,
    IReadOnlyList<string> AmountPaths,
    IReadOnlyList<string> PaymentIdPaths,
    IReadOnlyList<string> ReferencePaths,
    IReadOnlyList<string> CustomerReferencePaths,
    IReadOnlyList<string> OrderIdPaths,
    IReadOnlyList<string> CurrencyPaths,
    IReadOnlyList<string> CustomerNamePaths,
    IReadOnlyList<string> ReceivedAtPaths,
    IReadOnlyList<string> FailureReasonPaths,
    IReadOnlyList<string> UnixTimestampPaths)
{
    public static readonly ProviderPayloadShape Default = new(
        AmountRepresentation.MinorUnits,
        ["amount"],
        ["paymentId", "payment_id"],
        ["reference"],
        ["customerReference", "customer"],
        ["orderId", "order_id"],
        ["currency"],
        ["customerName"],
        ["receivedAt"],
        ["failureReason", "failureMessage"],
        ["created"]);
}

public interface IProviderAdapter
{
    // The provider key this adapter handles, lower-case. "*" means the default.
    string Provider { get; }

    ProviderPayloadShape Shape { get; }

    // Reads the provider event id and type from the envelope. Kept separate from
    // payment parsing because an unhandled event type must still be deduplicated.
    Result<(string EventId, string EventType)> ReadEnvelope(JsonElement root);
}

using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using PaymentReconciliation.Modules.Webhooks.Application;
using PaymentReconciliation.Modules.Webhooks.Infrastructure;
using Xunit;

namespace PaymentReconciliation.Tests.Unit;

public sealed class ProviderAdapterTests
{
    private static JsonWebhookPayloadParser Parser(params IProviderAdapter[] adapters)
        => new(
            new ProviderAdapterRegistry([new DefaultProviderAdapter(), .. adapters]),
            NullLogger<JsonWebhookPayloadParser>.Instance);

    private static string Payload(string amountLiteral) =>
        $$"""
        {
          "id": "evt_1",
          "type": "payment.succeeded",
          "created": 1764547200,
          "data": {
            "paymentId": "pi_1",
            "reference": "ORD-1",
            "amount": {{amountLiteral}},
            "currency": "usd"
          }
        }
        """;

    [Fact]
    public void Default_adapter_treats_amount_as_minor_units()
    {
        var result = Parser().Parse("mock", Payload("2000"));

        Assert.True(result.IsSuccess);
        Assert.Equal(20.00m, result.Value.Payment!.Amount);
    }

    [Fact]
    public void Major_units_adapter_does_not_divide_by_one_hundred()
    {
        var adapter = new FixedShapeAdapter("decimal-provider", AmountRepresentation.MajorUnits);

        var result = Parser(adapter).Parse("decimal-provider", Payload("20.00"));

        Assert.True(result.IsSuccess);

        // The whole point: 20.00 must stay 20.00. Under the old hardcoded /100 it
        // was recorded as 0.20, silently understating a real payment by 100x.
        Assert.Equal(20.00m, result.Value.Payment!.Amount);
    }

    [Fact]
    public void Same_amount_in_both_representations_produces_the_same_value()
    {
        var minor = Parser().Parse("mock", Payload("2000"));
        var major = Parser(new FixedShapeAdapter("decimal-provider", AmountRepresentation.MajorUnits))
            .Parse("decimal-provider", Payload("20.00"));

        Assert.Equal(minor.Value.Payment!.Amount, major.Value.Payment!.Amount);
    }

    [Fact]
    public void Unknown_provider_falls_back_to_the_default_shape()
    {
        var registry = new ProviderAdapterRegistry([new DefaultProviderAdapter()]);

        var adapter = registry.Resolve("never-heard-of-them");

        Assert.False(registry.IsKnown("never-heard-of-them"));
        Assert.Equal(AmountRepresentation.MinorUnits, adapter.Shape.Amount);
    }

    [Fact]
    public void Registered_adapter_wins_over_the_default()
    {
        var registry = new ProviderAdapterRegistry(
            [new DefaultProviderAdapter(), new FixedShapeAdapter("acme-pay", AmountRepresentation.MajorUnits)]);

        Assert.True(registry.IsKnown("acme-pay"));
        Assert.Equal(AmountRepresentation.MajorUnits, registry.Resolve("acme-pay").Shape.Amount);
        Assert.Equal(AmountRepresentation.MinorUnits, registry.Resolve("other").Shape.Amount);
    }

    private sealed class FixedShapeAdapter(string provider, AmountRepresentation amount) : IProviderAdapter
    {
        public string Provider => provider;

        public ProviderPayloadShape Shape => ProviderPayloadShape.Default with { Amount = amount };

        public SharedKernel.Results.Result<(string EventId, string EventType)> ReadEnvelope(JsonElement root)
            => new DefaultProviderAdapter().ReadEnvelope(root);
    }
}

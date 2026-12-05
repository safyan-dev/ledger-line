using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PaymentReconciliation.Modules.Webhooks.Application;
using PaymentReconciliation.Modules.Webhooks.Contracts;
using PaymentReconciliation.Modules.Webhooks.Domain;
using PaymentReconciliation.Modules.Webhooks.Infrastructure;
using PaymentReconciliation.SharedKernel.Cqrs;

namespace PaymentReconciliation.Modules.Webhooks;

public static class WebhooksModule
{
    public static IServiceCollection AddWebhooksModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddCqrsHandlers(typeof(WebhookEvent).Assembly);
        services.AddScoped<IWebhookEventRepository, WebhookEventRepository>();
        services.AddScoped<IWebhookSignatureVerifier, HmacWebhookSignatureVerifier>();
        services.AddSingleton<IProviderAdapter, DefaultProviderAdapter>();
        services.AddSingleton<ProviderAdapterRegistry>();
        services.AddSingleton<IWebhookPayloadParser, JsonWebhookPayloadParser>();
        services.AddScoped<IWebhookReporting, WebhookReporting>();

        services.Configure<WebhookIngestionOptions>(configuration.GetSection("Webhooks:Ingestion"));
        services.AddScoped<IWebhookEventClaimStore, WebhookEventClaimStore>();
        services.AddScoped<IWebhookOutbox, WebhookOutbox>();
        services.AddScoped<IWebhookRecoveryProcessor, WebhookRecoveryProcessor>();
        services.AddHostedService<WebhookOutboxWorker>();
        services.AddHostedService<WebhookRecoveryWorker>();

        return services;
    }
}

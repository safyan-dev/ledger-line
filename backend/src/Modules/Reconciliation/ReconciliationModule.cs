using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PaymentReconciliation.Modules.Reconciliation.Application;
using PaymentReconciliation.Modules.Reconciliation.Contracts;
using PaymentReconciliation.Modules.Reconciliation.Domain;
using PaymentReconciliation.Modules.Reconciliation.Infrastructure;
using PaymentReconciliation.SharedKernel.Cqrs;

namespace PaymentReconciliation.Modules.Reconciliation;

public static class ReconciliationModule
{
    public static IServiceCollection AddReconciliationModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddCqrsHandlers(typeof(ReconciliationRecord).Assembly);
        services.AddScoped<IReconciliationRepository, ReconciliationRepository>();
        services.AddScoped<IPaymentMatcher, PaymentMatcher>();
        services.AddScoped<IReconciliationReporting, ReconciliationReporting>();
        services.AddScoped<IReconciliationSettingsProvider, ReconciliationSettingsProvider>();
        services.AddScoped<ICutoffPolicy, CutoffPolicy>();
        services.AddScoped<IReconciliationCutoffProcessor, ReconciliationCutoffProcessor>();
        services.AddScoped<IReconcileRequestQueue, ReconcileRequestQueue>();
        services.AddScoped<IReconciliationWorkerProcessor, ReconciliationWorkerProcessor>();
        services.AddScoped<IReviewSlaProcessor, ReviewSlaProcessor>();
        services.Configure<ReconciliationCutoffOptions>(configuration.GetSection("Reconciliation:Cutoff"));
        services.Configure<ReconciliationSlaOptions>(configuration.GetSection("Reconciliation:Sla"));
        services.AddHostedService<ReconciliationWorker>();
        services.AddHostedService<ReconciliationRecheckWorker>();
        services.AddHostedService<ReviewSlaWorker>();
        return services;
    }
}

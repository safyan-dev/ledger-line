using FluentValidation;
using Microsoft.EntityFrameworkCore;
using PaymentReconciliation.Modules.Reconciliation.Domain;
using PaymentReconciliation.Persistence.Abstractions;
using PaymentReconciliation.SharedKernel.Abstractions;
using PaymentReconciliation.SharedKernel.Cqrs;
using PaymentReconciliation.SharedKernel.Domain;
using PaymentReconciliation.SharedKernel.Results;

namespace PaymentReconciliation.Modules.Reconciliation.Application;

public sealed record ReconciliationSettingsDto(
    bool AutoMatchEnabled,
    IReadOnlyList<string> EnabledStrategies,
    int AmountDateWindowDays);

public interface IReconciliationSettingsProvider
{
    Task<ReconciliationSettings> GetAsync(CancellationToken cancellationToken = default);
}

public sealed class ReconciliationSettingsProvider(IAppDbContext dbContext, ITenantContext tenantContext)
    : IReconciliationSettingsProvider
{
    private ReconciliationSettings? cached;

    public async Task<ReconciliationSettings> GetAsync(CancellationToken cancellationToken = default)
    {
        if (cached is not null)
        {
            return cached;
        }

        var tenantId = tenantContext.TenantId
            ?? throw new InvalidOperationException("Matching requires a resolved tenant.");

        cached = await dbContext.Set<ReconciliationSettings>()
            .FirstOrDefaultAsync(settings => settings.Id == tenantId, cancellationToken)
            ?? ReconciliationSettings.Defaults(tenantId);

        return cached;
    }
}

public sealed record GetReconciliationSettingsQuery : IQuery<ReconciliationSettingsDto>;

public sealed class GetReconciliationSettingsHandler(IReconciliationSettingsProvider provider)
    : IQueryHandler<GetReconciliationSettingsQuery, ReconciliationSettingsDto>
{
    public async Task<Result<ReconciliationSettingsDto>> Handle(
        GetReconciliationSettingsQuery query,
        CancellationToken cancellationToken)
    {
        var settings = await provider.GetAsync(cancellationToken);
        return Result.Success(new ReconciliationSettingsDto(
            settings.AutoMatchEnabled,
            [.. settings.EnabledStrategies.Select(strategy => strategy.ToString())],
            settings.AmountDateWindowDays));
    }
}

public sealed record UpdateReconciliationSettingsCommand(
    bool AutoMatchEnabled,
    IReadOnlyList<string> EnabledStrategies,
    int AmountDateWindowDays) : ICommand<ReconciliationSettingsDto>;

public sealed class UpdateReconciliationSettingsValidator
    : AbstractValidator<UpdateReconciliationSettingsCommand>
{
    private static readonly HashSet<string> ValidStrategies =
        [.. Enum.GetNames<MatchStrategy>().Except([nameof(MatchStrategy.None), nameof(MatchStrategy.Manual)])];

    public UpdateReconciliationSettingsValidator()
    {
        RuleFor(command => command.AmountDateWindowDays)
            .InclusiveBetween(1, 30)
            .WithMessage("The amount and date window must be between 1 and 30 days.");

        RuleFor(command => command.EnabledStrategies)
            .Must(strategies => strategies.Distinct().Count() == strategies.Count)
            .WithMessage("Each matching strategy can be enabled at most once.")
            .Must(strategies => strategies.All(ValidStrategies.Contains))
            .WithMessage("Unknown matching strategy.")
            .Must((command, strategies) => !command.AutoMatchEnabled || strategies.Count > 0)
            .WithMessage("Auto match requires at least one enabled strategy.");
    }
}

public sealed class UpdateReconciliationSettingsHandler(
    IAppDbContext dbContext,
    ITenantContext tenantContext,
    IFeatureGate featureGate)
    : ICommandHandler<UpdateReconciliationSettingsCommand, ReconciliationSettingsDto>
{
    public async Task<Result<ReconciliationSettingsDto>> Handle(
        UpdateReconciliationSettingsCommand command,
        CancellationToken cancellationToken)
    {
        var featureCheck = await featureGate.EnsureEnabledAsync("reconciliation.advanced", cancellationToken);
        if (featureCheck.IsFailure)
        {
            return Result.Failure<ReconciliationSettingsDto>(featureCheck.Error!);
        }

        var tenantId = tenantContext.TenantId
            ?? throw new InvalidOperationException("Settings require a resolved tenant.");

        var settings = await dbContext.Set<ReconciliationSettings>()
            .FirstOrDefaultAsync(candidate => candidate.Id == tenantId, cancellationToken);

        if (settings is null)
        {
            settings = ReconciliationSettings.Defaults(tenantId);
            dbContext.Set<ReconciliationSettings>().Add(settings);
        }

        var strategies = command.EnabledStrategies
            .Select(Enum.Parse<MatchStrategy>)
            .ToList();

        // Update raises the settings_updated event on the tracked entity, so
        // TransactionBehavior dispatches it (and its audit trail) on commit.
        settings.Update(command.AutoMatchEnabled, strategies, command.AmountDateWindowDays, AuditActor.System);

        return Result.Success(new ReconciliationSettingsDto(
            settings.AutoMatchEnabled,
            [.. settings.EnabledStrategies.Select(strategy => strategy.ToString())],
            settings.AmountDateWindowDays));
    }
}

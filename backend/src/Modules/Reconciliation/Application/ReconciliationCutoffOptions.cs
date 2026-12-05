namespace PaymentReconciliation.Modules.Reconciliation.Application;

public sealed class ReconciliationCutoffOptions
{
    public bool Enabled { get; set; } = true;

    public int WindowMinutes { get; set; } = 120;

    public int MaxAttempts { get; set; } = 6;

    public int RecheckIntervalMinutes { get; set; } = 15;

    public int LeaseMinutes { get; set; } = 10;

    public int BatchSize { get; set; } = 50;

    public int PollMilliseconds { get; set; } = 500;
}

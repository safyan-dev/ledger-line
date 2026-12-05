namespace PaymentReconciliation.Modules.Reconciliation.Contracts;

public sealed class ReconciliationSlaOptions
{
    public bool Enabled { get; set; } = true;

    public int DefaultHours { get; set; } = 48;

    // Per-outcome overrides keyed by outcome name, e.g. { "AmountMismatch": 24 }.
    public Dictionary<string, int> OutcomeHours { get; set; } = [];

    public int? HoursFor(string outcome)
        => OutcomeHours.TryGetValue(outcome, out var hours) ? hours : DefaultHours;
}

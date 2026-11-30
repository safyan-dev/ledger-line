using System.Text.RegularExpressions;
using Xunit;

namespace PaymentReconciliation.Tests.Unit.Architecture;

// Step 2 decoupled reconciliation from the payment write transaction. That is the
// whole point of the change: a matching failure must never roll back a valid
// payment. This test fails if the coupling is reintroduced, which is easy to do
// by simply re-registering the handler against PaymentRecorded.
public sealed class ReconciliationDecouplingTests
{
    [Fact]
    public void Reconcile_payment_handler_is_not_a_domain_event_handler()
    {
        var source = File.ReadAllText(Path.Combine(
            BackendRoot(),
            "src", "Modules", "Reconciliation", "Application", "ReconcilePaymentHandler.cs"));

        Assert.DoesNotContain("IDomainEventHandler<PaymentRecorded>", source, StringComparison.Ordinal);
        Assert.Contains("ICommandHandler<ReconcilePaymentCommand, Unit>", source, StringComparison.Ordinal);
    }

    [Fact]
    public void Payment_recorded_only_enqueues_reconciliation()
    {
        var source = File.ReadAllText(Path.Combine(
            BackendRoot(),
            "src", "Modules", "Reconciliation", "Application", "EnqueueReconciliationHandler.cs"));

        // The enqueue handler must stay a write-only handler: no matcher, no
        // allocation, no payment mutation.
        Assert.Contains("IDomainEventHandler<PaymentRecorded>", source, StringComparison.Ordinal);
        Assert.DoesNotContain("IPaymentMatcher", source, StringComparison.Ordinal);
        Assert.DoesNotContain("IOrdersFacade", source, StringComparison.Ordinal);
        Assert.DoesNotContain("MarkMatchedAsync", source, StringComparison.Ordinal);
        Assert.DoesNotContain("MarkUnmatchedAsync", source, StringComparison.Ordinal);
        Assert.DoesNotContain("AllocatePaymentAsync", source, StringComparison.Ordinal);
    }

    [Fact]
    public void Reconcile_request_claim_uses_skip_locked()
    {
        var source = File.ReadAllText(Path.Combine(
            BackendRoot(),
            "src", "Modules", "Reconciliation", "Infrastructure", "ReconcileRequestQueue.cs"));

        // Multiple worker replicas must be able to drain one queue safely.
        Assert.Contains("FOR UPDATE SKIP LOCKED", source, StringComparison.Ordinal);
    }

    [Fact]
    public void Reconcile_request_table_is_tenant_owned()
    {
        var source = File.ReadAllText(Path.Combine(
            BackendRoot(),
            "src", "Modules", "Reconciliation", "Domain", "ReconcileRequest.cs"));

        Assert.Contains("ITenantOwned", source, StringComparison.Ordinal);
    }

    private static string BackendRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);

        while (directory is not null)
        {
            if (Directory.Exists(Path.Combine(directory.FullName, "src", "Modules")))
            {
                return directory.FullName;
            }

            directory = directory.Parent;
        }

        throw new InvalidOperationException("Could not locate the backend root from the test output directory.");
    }
}

# Reconciliation

## Pipeline

```
POST /api/webhooks/{provider}
  → verify signature, dedupe by (provider, provider_event_id)
  → INSERT webhook_event(status = Received)          ← ack returns here
        ↓  outbox claim: FOR UPDATE SKIP LOCKED
Ingestion worker
  → parse + normalize
  → create/update Payment
  → dispatch PaymentRecorded
        ↓  same transaction: INSERT reconcile_request
        ─── commit ─────────────────────────────────────
        ↓  worker claim: FOR UPDATE SKIP LOCKED
Reconciliation worker
  → match against orders (order id → reference → customer+amount → amount+date)
  → Matched / PartiallyMatched / AmountMismatch / Overpaid / Ambiguous / PendingCutoff
        ↓
Cut-off recheck (scheduled)
  → re-run PendingCutoff once its window closes
```

## Two stages, not one

Reconciliation is **not** part of the payment write. `PaymentRecorded` only
enqueues a `reconcile_request` row in the same transaction as the payment, so the
request cannot be lost; the matching work then runs in its own transaction.

This matters for three reasons:

1. A matching failure cannot roll back a payment that the provider really sent.
   Previously a matcher exception or a failed allocation aborted the whole
   webhook, losing a real money event.
2. The payment write stays short, so webhook throughput is not tied to matching
   cost.
3. Matching can retry with backoff instead of failing the ingest.

The visible consequence: a payment exists before its reconciliation record does.
Its status stays `Received` in that window. Callers must not assume that a
`Received` payment has been matched already — poll or subscribe.

Requests are claimed with `FOR UPDATE SKIP LOCKED`, so several worker replicas can
drain the same queue without double-processing. A unique partial index on
`(tenant_id, payment_id)` where the request is open prevents a retried webhook
from queueing the same payment twice.


## Outcomes

| Outcome | Meaning | Terminal |
|---|---|---|
| `Matched` | Payment equals the order's expected amount | yes |
| `PartiallyMatched` | Payment contributes to a not-yet-complete order | yes |
| `AmountMismatch` | A single candidate order exists but the amount differs | yes |
| `Overpaid` | Allocating would exceed the expected amount | yes |
| `Ambiguous` | More than one candidate order | yes |
| `Unmatched` | No candidate, or a deferred record that expired | yes |
| `ManuallyMatched` | Resolved by a person | yes |
| `PendingCutoff` | No candidate order *yet*; awaiting another window | **no** |

## Cut-off handling

A payment can arrive before its order exists, or close to a period boundary. The
ByteByteGo reconciliation post calls this a *temporary break*: the record is
missing from the current window but appears in the next.

**Deferral applies only when there is no candidate order at all**
(`Outcome == Unmatched && OrderId is null && Strategy == None`). A definitive
break — amount mismatch, overpayment, currency mismatch, ambiguity — is decided
immediately and never deferred, because waiting cannot change it; it belongs in
manual review.

`PendingCutoff` records carry:

- `recheck_after` — when the next attempt is due
- `cutoff_attempts` — how many rechecks have run

The recheck pass (`ReconciliationCutoffProcessor`, driven by
`ReconciliationRecheckWorker`):

- re-matches the payment against current orders;
- on success, allocates the payment and marks it matched, then resolves the record
  — the same treatment an immediate match receives, so the order balance and
  payment status cannot drift apart;
- on another miss, defers again until `MaxAttempts`, then expires to `Unmatched`
  and marks the payment unmatched.

Configuration lives under `Reconciliation:Cutoff` in `appsettings.json`.

## Period boundaries

All day and month boundaries are **tenant-local**, resolved from
`Tenant.TimeZone` through `ITenantTimeZone`. They are not UTC.

This matters more than it looks. For a UTC+5 tenant:

- a payment at `23:59:55` local is `18:59:55 UTC` — nowhere near a UTC midnight,
  so a UTC cut-off would never treat it as a boundary case;
- the quota month, the dashboard's "payments today" tile, and the cut-off edge
  would all be attributed to the wrong day or month.

`IClock.UtcNow` decides *when* to evaluate; `ITenantTimeZone` decides *which
period* that instant belongs to.

## Dashboard

`PendingCutoff` is not terminal, so the dashboard excludes it from both the
exception count and the match-rate denominator. Counting a record as an exception
before it has had a chance to match would make the number noisy and wrong.

## Throughput

| Concern | Approach |
|---|---|
| Ack latency | One INSERT before responding; nothing else runs inline. |
| Drain rate | Batched claim (`OutboxBatchSize`) with bounded parallelism (`OutboxConcurrency`), each item in its own DI scope. A serial loop capped the pipeline near 40 events/sec. |
| Horizontal scale | `FOR UPDATE SKIP LOCKED` on both queues, so replicas drain one queue without double-processing. |
| Plan limits | Atomic conditional `UPDATE` on `usage_counters`. No per-tenant advisory lock, no monthly `COUNT(*)`. |
| Lookup cost | `orders (tenant_id, expected_amount, currency, created_at)` for the amount+date strategy; partial index for the outbox claim. |

## Provider normalization

`IProviderAdapter` declares how one provider's payload maps onto the canonical
shape: amount representation, identifier paths, timestamp fields, and formats.
`DefaultProviderAdapter` reproduces the original envelope and is the fallback, so
unknown providers behave exactly as before and the fallback is logged once.

The reason this matters: the amount representation used to be hardcoded as minor
units. A provider sending decimal majors was divided by 100 and recorded at one
hundredth of its real value — a silent 100× error in the worst possible place.
The representation is now declared per provider and covered by a test that asserts
both representations produce the same amount.

## Idempotency

Each reconciliation record carries the `request_id` that produced it, with a
unique index on `(tenant_id, payment_id, request_id)`. A retried request therefore
cannot append a second record. The pre-existing unique index only guarded
*winning* outcomes, so retries could previously add duplicate `Unmatched` rows.

## Period boundaries

Covered above — all boundaries are tenant-local, from `Tenant.TimeZone`.
`IClock.UtcNow` decides *when* to evaluate; `ITenantTimeZone` decides *which*
period the instant belongs to.


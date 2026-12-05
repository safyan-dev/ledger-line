using System.Security.Cryptography;
using System.Text;
using PaymentReconciliation.SharedKernel.Abstractions;
using PaymentReconciliation.SharedKernel.Domain;

namespace PaymentReconciliation.SharedKernel.Domain;

// One row per client-supplied idempotency key. The unique (tenant, key) index
// makes a concurrent duplicate submit a guaranteed 409; the stored result id
// lets a retry after a lost response replay the original outcome.
public sealed class IdempotencyResult : AggregateRoot, ITenantOwned
{
    private IdempotencyResult()
    {
    }

    private IdempotencyResult(
        Guid id,
        Guid tenantId,
        string key,
        string endpoint,
        string requestHash,
        string responseKind,
        Guid resultId,
        DateTimeOffset createdAt)
        : base(id)
    {
        TenantId = tenantId;
        Key = key;
        Endpoint = endpoint;
        RequestHash = requestHash;
        ResponseKind = responseKind;
        ResultId = resultId;
        CreatedAt = createdAt;
    }

    public Guid TenantId { get; private set; }

    public string Key { get; private set; } = string.Empty;

    public string Endpoint { get; private set; } = string.Empty;

    public string RequestHash { get; private set; } = string.Empty;

    public string ResponseKind { get; private set; } = string.Empty;

    public Guid ResultId { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public static IdempotencyResult Create(
        Guid tenantId,
        string key,
        string endpoint,
        string requestHash,
        string responseKind,
        Guid resultId,
        DateTimeOffset? createdAt = null)
    {
        if (string.IsNullOrWhiteSpace(key))
        {
            throw new DomainException("An idempotency result requires a key.");
        }

        return new IdempotencyResult(
            Guid.NewGuid(),
            tenantId,
            key.Trim(),
            endpoint,
            requestHash,
            responseKind,
            resultId,
            createdAt ?? DateTimeOffset.UtcNow);
    }

    public static string HashRequest(params object?[] fields)
    {
        var canonical = string.Join(
            '\u001f',
            fields.Select(field => Convert.ToString(field, System.Globalization.CultureInfo.InvariantCulture)));
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(canonical)));
    }
}

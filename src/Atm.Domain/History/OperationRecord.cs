using Atm.Domain.ValueObjects;

namespace Atm.Domain.History;

public sealed class OperationRecord
{
    public OperationRecord(
        OperationRecordId id,
        AccountNumber accountNumber,
        OperationType type,
        Price amount,
        Price balanceAfter,
        DateTimeOffset occurredAt)
    {
        Id = id;
        AccountNumber = accountNumber;
        Type = type;
        Amount = amount;
        BalanceAfter = balanceAfter;
        OccurredAt = occurredAt;
    }

    public OperationRecordId Id { get; }

    public AccountNumber AccountNumber { get; }

    public OperationType Type { get; }

    public Price Amount { get; }

    public Price BalanceAfter { get; }

    public DateTimeOffset OccurredAt { get; }
}

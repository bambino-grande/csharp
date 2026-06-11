using Atm.Domain.History;
using Atm.Domain.ValueObjects;

namespace Atm.Application.Contracts.Accounts.Models;

public sealed record OperationRecordDto(
    OperationRecordId Id,
    AccountNumber AccountNumber,
    OperationType Type,
    Price Amount,
    Price BalanceAfter,
    DateTimeOffset OccurredAt);

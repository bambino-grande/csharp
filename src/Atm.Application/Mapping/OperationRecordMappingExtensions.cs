using Atm.Application.Contracts.Accounts.Models;
using Atm.Domain.History;

namespace Atm.Application.Mapping;

public static class OperationRecordMappingExtensions
{
    public static OperationRecordDto MapToDto(this OperationRecord record)
        => new OperationRecordDto(
            record.Id,
            record.AccountNumber,
            record.Type,
            record.Amount,
            record.BalanceAfter,
            record.OccurredAt);
}

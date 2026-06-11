using Atm.Application.Abstractions.Persistence.Repositories;
using Atm.Application.Abstractions.Queries;
using Atm.Domain.History;

namespace Atm.Tests.Mocks;

internal sealed class RecordingOperationHistoryRepository : IOperationHistoryRepository
{
    private readonly List<OperationRecord> _records = [];

    public int AddCallCount { get; private set; }

    public OperationRecord? LastAddedRecord { get; private set; }

    public OperationRecord Add(OperationRecord record)
    {
        AddCallCount++;
        LastAddedRecord = record;
        _records.Add(record);
        return record;
    }

    public IEnumerable<OperationRecord> Query(OperationHistoryQuery query)
    {
        if (query.AccountNumbers.Length == 0)
            return _records;

        return _records.Where(r => query.AccountNumbers.Contains(r.AccountNumber));
    }
}

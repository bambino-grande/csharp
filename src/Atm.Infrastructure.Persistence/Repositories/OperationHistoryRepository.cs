using Atm.Application.Abstractions.Persistence.Repositories;
using Atm.Application.Abstractions.Queries;
using Atm.Domain.History;

namespace Atm.Infrastructure.Persistence.Repositories;

public sealed class OperationHistoryRepository : IOperationHistoryRepository
{
    private readonly List<OperationRecord> _values = [];

    public OperationRecord Add(OperationRecord record)
    {
        _values.Add(record);
        return record;
    }

    public IEnumerable<OperationRecord> Query(OperationHistoryQuery query)
    {
        return _values.Where(x => query.AccountNumbers is [] || query.AccountNumbers.Contains(x.AccountNumber));
    }
}

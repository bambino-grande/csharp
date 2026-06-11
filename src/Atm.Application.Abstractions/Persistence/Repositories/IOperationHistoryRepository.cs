using Atm.Application.Abstractions.Queries;
using Atm.Domain.History;

namespace Atm.Application.Abstractions.Persistence.Repositories;

public interface IOperationHistoryRepository
{
    OperationRecord Add(OperationRecord record);

    IEnumerable<OperationRecord> Query(OperationHistoryQuery query);
}

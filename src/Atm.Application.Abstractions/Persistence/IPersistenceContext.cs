using Atm.Application.Abstractions.Persistence.Repositories;

namespace Atm.Application.Abstractions.Persistence;

public interface IPersistenceContext
{
    IAccountRepository Accounts { get; }

    ISessionRepository Sessions { get; }

    IOperationHistoryRepository OperationHistory { get; }
}

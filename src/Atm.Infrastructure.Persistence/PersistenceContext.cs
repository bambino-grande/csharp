using Atm.Application.Abstractions.Persistence;
using Atm.Application.Abstractions.Persistence.Repositories;

namespace Atm.Infrastructure.Persistence;

internal sealed class PersistenceContext : IPersistenceContext
{
    public PersistenceContext(
        IAccountRepository accounts,
        ISessionRepository sessions,
        IOperationHistoryRepository operationHistory)
    {
        Accounts = accounts;
        Sessions = sessions;
        OperationHistory = operationHistory;
    }

    public IAccountRepository Accounts { get; }

    public ISessionRepository Sessions { get; }

    public IOperationHistoryRepository OperationHistory { get; }
}

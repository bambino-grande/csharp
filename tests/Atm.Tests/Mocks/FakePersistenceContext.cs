using Atm.Application.Abstractions.Persistence;
using Atm.Application.Abstractions.Persistence.Repositories;

namespace Atm.Tests.Mocks;

internal sealed class FakePersistenceContext : IPersistenceContext
{
    public FakePersistenceContext(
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
